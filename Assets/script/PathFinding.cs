using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathfindingManager : MonoBehaviour
{
    public static PathfindingManager Instance;

    [Header("General")]
    public LayerMask obstacleMask;            // Layer dos obstáculos
    public float agentRadius = 0.4f;         // raio do agente para checagens
    public float requestCooldown = 0.2f;     // tempo mínimo entre recomputos por agente

    [Header("Hierarchy")]
    public float coarseSpacing = 6f;         // spacing grosso (usado para A* inicial)
    public float fineSpacing = 1f;           // spacing fino (usado para refinar localmente)
    public float refineRadius = 10f;         // raio em que vamos refinar localmente

    [Header("Performance")]
    public int maxRequestsPerFrame = 2;      // quantos pedidos o manager processa por frame

    // cache simples: chave string (posStart_rounded|posEnd_rounded) -> caminho
    private Dictionary<string, List<Vector3>> pathCache = new Dictionary<string, List<Vector3>>();

    // fila de pedidos
    private Queue<PathRequest> requestQueue = new Queue<PathRequest>();

    // controle de cooldown por requester (evita recalcular sempre)
    private Dictionary<int, float> lastRequestTime = new Dictionary<int, float>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void FixedUpdate()
    {
        // Processa alguns pedidos por frame para espalhar carga
        int processed = 0;
        while (processed < maxRequestsPerFrame && requestQueue.Count > 0)
        {
            var req = requestQueue.Dequeue();
            StartCoroutine(ProcessRequestCoroutine(req));
            processed++;
        }
    }

    // Public: solicitar caminho (retorna via callback)
    // requesterId: use GetInstanceID() do agente para cooldown
    public void RequestPath(Vector3 start, Vector3 end, Action<List<Vector3>> callback, int requesterId = 0)
    {
        // cooldown por agente
        if (requesterId != 0)
        {
            if (lastRequestTime.TryGetValue(requesterId, out float t))
            {
                if (Time.time - t < requestCooldown)
                {
                    // devolve null ou caminho já cacheado se existir
                    callback?.Invoke(null);
                    return;
                }
            }
            lastRequestTime[requesterId] = Time.time;
        }

        string key = CacheKey(start, end);
        if (pathCache.TryGetValue(key, out List<Vector3> cached))
        {
            // devolve cópia do caminho já cacheado
            callback?.Invoke(new List<Vector3>(cached));
            return;
        }

        // enfileira pedido
        requestQueue.Enqueue(new PathRequest(start, end, callback, key));
    }

    // Coroutine que processa pedido (faz coarse A* + refina)
    private IEnumerator ProcessRequestCoroutine(PathRequest req)
    {
        // 1) Coarse A* (menos nodes)
        var coarsePath = AStarOnDemand(req.start, req.end, coarseSpacing, maxNodes: 20000);
        yield return null; // deixa o frame respirar

        if (coarsePath == null || coarsePath.Count == 0)
        {
            // sem caminho no nível coarse -> tentar direto com fine (pequeno limite)
            var fallback = AStarOnDemand(req.start, req.end, fineSpacing, maxNodes: 10000);
            if (fallback == null || fallback.Count == 0)
            {
                req.callback?.Invoke(null);
                yield break;
            }
            else
            {
                pathCache[req.cacheKey] = new List<Vector3>(fallback);
                req.callback?.Invoke(new List<Vector3>(fallback));
                yield break;
            }
        }

        // 2) Refinamento local: para cada segmento coarse attempta refinar dentro de refineRadius
        List<Vector3> refined = new List<Vector3>();
        for (int i = 0; i < coarsePath.Count - 1; i++)
        {
            Vector3 a = coarsePath[i];
            Vector3 b = coarsePath[i + 1];

            // área de refinamento centrada no segmento
            Vector3 center = (a + b) * 0.5f;
            float areaRadius = Mathf.Min(refineRadius, Vector3.Distance(a, b) * 1.5f + refineRadius * 0.5f);

            var localPath = AStarOnDemand(a, b, fineSpacing, areaCenter: center, areaRadius: areaRadius, maxNodes: 3000);
            if (localPath != null && localPath.Count >= 2)
            {
                // append (evita duplicar ponto)
                if (refined.Count == 0) refined.AddRange(localPath);
                else
                {
                    // remove primeiro se igual ao último
                    if (Vector3.Distance(refined[refined.Count - 1], localPath[0]) < 0.01f)
                    {
                        localPath.RemoveAt(0);
                    }
                    refined.AddRange(localPath);
                }
            }
            else
            {
                // se não refinou, apenas conecta coarse
                if (refined.Count == 0) refined.Add(a);
                refined.Add(b);
            }

            // periodicamente yield para não travar
            if (i % 4 == 0) yield return null;
        }

        // guarda cache e devolve
        pathCache[req.cacheKey] = new List<Vector3>(refined);
        req.callback?.Invoke(new List<Vector3>(refined));
    }

    // A* on-demand: cria nós quando necessários; opcionalmente limita a área (center+radius)
    private List<Vector3> AStarOnDemand(Vector3 startWorld, Vector3 endWorld, float spacing,
                                       Vector3? areaCenter = null, float areaRadius = 0f, int maxNodes = 10000)
    {
        Vector2Int start = WorldToCell(startWorld, spacing);
        Vector2Int end = WorldToCell(endWorld, spacing);

        Func<Vector2Int, Vector3> CellToWorld = (cell) => new Vector3(cell.x * spacing, cell.y * spacing, 0f);

        // quick check: if start or end inside obstacle (by circle), try to nudge them
        if (Physics2D.OverlapCircle(startWorld, agentRadius, obstacleMask))
        {
            // tenta encontrar ponto próximo livre
            startWorld = NudgeOutside(startWorld);
            start = WorldToCell(startWorld, spacing);
        }
        if (Physics2D.OverlapCircle(endWorld, agentRadius, obstacleMask))
        {
            endWorld = NudgeOutside(endWorld);
            end = WorldToCell(endWorld, spacing);
        }

        var open = new SimplePriorityQueue();
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var gScore = new Dictionary<Vector2Int, float>();
        var fScore = new Dictionary<Vector2Int, float>();
        var visited = new HashSet<Vector2Int>();

        open.Enqueue(start, 0);
        gScore[start] = 0;
        fScore[start] = Heuristic(start, end);

        int nodesProcessed = 0;

        while (open.Count > 0)
        {
            Vector2Int current = open.Dequeue();

            if (current == end)
            {
                // reconstrói caminho
                List<Vector3> path = new List<Vector3>();
                Vector2Int node = current;
                while (cameFrom.ContainsKey(node))
                {
                    path.Insert(0, CellToWorld(node));
                    node = cameFrom[node];
                }
                path.Insert(0, CellToWorld(start));
                return path;
            }

            visited.Add(current);
            nodesProcessed++;
            if (nodesProcessed > maxNodes) break;

            // vizinhos 4 direções (pode adicionar diagonais se quiser)
            foreach (var dir in Neighbors4)
            {
                Vector2Int neighbour = new Vector2Int(current.x + dir.x, current.y + dir.y);

                // se área limitada, recusa se fora
                if (areaCenter.HasValue)
                {
                    Vector3 nPos = CellToWorld(neighbour);
                    if (Vector3.Distance(nPos, areaCenter.Value) > areaRadius) continue;
                }

                if (visited.Contains(neighbour)) continue;

                // walkable? checa colisão ao redor do ponto
                Vector3 neighbourWorld = CellToWorld(neighbour);
                if (Physics2D.OverlapCircle(neighbourWorld, agentRadius * 0.9f, obstacleMask)) continue;

                float tentativeG = gScore.ContainsKey(current) ? gScore[current] + spacing : float.PositiveInfinity;
                if (!gScore.ContainsKey(neighbour) || tentativeG < gScore[neighbour])
                {
                    cameFrom[neighbour] = current;
                    gScore[neighbour] = tentativeG;
                    fScore[neighbour] = tentativeG + Heuristic(neighbour, end);
                    if (!open.Contains(neighbour)) open.Enqueue(neighbour, fScore[neighbour]);
                    else open.UpdatePriority(neighbour, fScore[neighbour]);
                }
            }
        }

        // sem caminho
        return null;
    }

    // heurística Manhattan (funciona bem para grid)
    private float Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private Vector2Int WorldToCell(Vector3 world, float spacing)
    {
        int x = Mathf.RoundToInt(world.x / spacing);
        int y = Mathf.RoundToInt(world.y / spacing);
        return new Vector2Int(x, y);
    }

    private Vector3 NudgeOutside(Vector3 point)
    {
        // tenta achar próximo ponto livre (espiral)
        float step = fineSpacing;
        for (int r = 1; r <= 8; r++)
        {
            for (int dx = -r; dx <= r; dx++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    Vector3 cand = point + new Vector3(dx * step, dy * step, 0f);
                    if (!Physics2D.OverlapCircle(cand, agentRadius, obstacleMask)) return cand;
                }
            }
        }
        return point; // se não achou, retorna original
    }

    private string CacheKey(Vector3 a, Vector3 b)
    {
        // arredonda posições para reduzir entradas no cache (evita keys quase iguais)
        int ax = Mathf.RoundToInt(a.x * 10f);
        int ay = Mathf.RoundToInt(a.y * 10f);
        int bx = Mathf.RoundToInt(b.x * 10f);
        int by = Mathf.RoundToInt(b.y * 10f);
        return $"{ax}_{ay}|{bx}_{by}";
    }

    // 4 vizinhos (Up, Down, Left, Right)
    private static readonly Vector2Int[] Neighbors4 = new Vector2Int[] {
        new Vector2Int(0,1), new Vector2Int(0,-1), new Vector2Int(1,0), new Vector2Int(-1,0)
    };

    // classe de pedido
    private class PathRequest
    {
        public Vector3 start, end;
        public Action<List<Vector3>> callback;
        public string cacheKey;
        public PathRequest(Vector3 s, Vector3 e, Action<List<Vector3>> cb, string key)
        {
            start = s; end = e; callback = cb; cacheKey = key;
        }
    }

    // ---- Simple priority queue para A* (min-heap simplificado) ----
    // uso interno; funciona com Vector2Int keys
    private class SimplePriorityQueue
    {
        private List<(Vector2Int node, float pri)> list = new List<(Vector2Int, float)>();
        public int Count => list.Count;
        public void Enqueue(Vector2Int n, float p) { list.Add((n, p)); }
        public Vector2Int Dequeue()
        {
            int idx = 0;
            float best = list[0].pri;
            for (int i = 1; i < list.Count; i++)
            {
                if (list[i].pri < best) { best = list[i].pri; idx = i; }
            }
            var val = list[idx].node;
            list.RemoveAt(idx);
            return val;
        }
        public bool Contains(Vector2Int n)
        {
            for (int i = 0; i < list.Count; i++) if (list[i].node == n) return true;
            return false;
        }
        public void UpdatePriority(Vector2Int n, float p)
        {
            for (int i = 0; i < list.Count; i++) if (list[i].node == n) { list[i] = (n, p); return; }
        }
    }
}
