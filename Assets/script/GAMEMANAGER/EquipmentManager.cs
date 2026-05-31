using Ink.Parsed;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public GameObject player;
 
    public List<GameObject> armas = new List<GameObject>();
    private static EquipmentManager _instance;
    public static EquipmentManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<EquipmentManager>();
                if (_instance == null)
                {
                    GameObject prefab = Resources.Load<GameObject>("Game Control/EquipmentManager");
                    if (prefab != null)
                    {
                        GameObject EM = Instantiate(prefab);
                        _instance = EM.GetComponent<EquipmentManager>();
                    }
                }
            }

            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Update()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player");
    }

    public bool AdicionarArma(string weaponName)
    {
        if (string.IsNullOrEmpty(weaponName))
            return false;

        GameObject weaponGiven = Resources.Load<GameObject>("Armas/" + weaponName);
        if (weaponGiven == null)
        {
            weaponGiven = FindWeaponPrefabByName(weaponName);
        }

        if (weaponGiven == null)
        {
            Debug.LogWarning($"EquipmentManager: não encontrou arma '{weaponName}' em Resources/Armas.");
            return false;
        }

        return AddWeaponPrefab(weaponGiven);
    }

    public bool AdicionarArma(ArmaOBJ novaArma)
    {
        if (novaArma == null)
            return false;

        GameObject weaponGiven = FindWeaponPrefabByArmaOBJ(novaArma);
        if (weaponGiven == null)
        {
            Debug.LogWarning($"EquipmentManager: não encontrou prefab de arma para ArmaOBJ '{novaArma.nome}'.");
            return false;
        }

        return AddWeaponPrefab(weaponGiven);
    }

    public void AtualizarArmasDeMaleta(ArmaOBJ slot1, ArmaOBJ slot2)
    {
        armas.Clear();
        AddWeaponFromSlot(slot1);
        AddWeaponFromSlot(slot2);
    }

    private void AddWeaponFromSlot(ArmaOBJ armaObj)
    {
        if (armaObj == null) return;

        GameObject weaponGiven = FindWeaponPrefabByArmaOBJ(armaObj);
        if (weaponGiven != null && !armas.Contains(weaponGiven))
        {
            armas.Add(weaponGiven);
        }
    }

    private bool AddWeaponPrefab(GameObject weaponPrefab)
    {
        if (weaponPrefab == null)
            return false;

        if (armas.Contains(weaponPrefab))
            return false;

        armas.Add(weaponPrefab);
        return true;
    }

    private GameObject FindWeaponPrefabByArmaOBJ(ArmaOBJ armaObj)
    {
        GameObject weaponGiven = Resources.Load<GameObject>("Armas/" + armaObj.nome);
        if (weaponGiven != null)
            return weaponGiven;

        GameObject[] allWeapons = Resources.LoadAll<GameObject>("Armas");
        foreach (var wp in allWeapons)
        {
            arma armaComponent = wp.GetComponent<arma>();
            if (armaComponent != null && armaComponent.ArmaObj == armaObj)
                return wp;
        }

        return null;
    }

    private GameObject FindWeaponPrefabByName(string weaponName)
    {
        GameObject[] allWeapons = Resources.LoadAll<GameObject>("Armas");
        foreach (var wp in allWeapons)
        {
            if (wp.name.Equals(weaponName))
                return wp;

            arma armaComponent = wp.GetComponent<arma>();
            if (armaComponent != null && armaComponent.ArmaObj != null && armaComponent.ArmaObj.nome == weaponName)
                return wp;
        }

        return null;
    }

    
}
