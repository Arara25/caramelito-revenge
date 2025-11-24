using Ink.Parsed;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public GameObject player;
 

    private static EquipmentManager _instance;
    public static EquipmentManager Instance
    {
        get
        {
            if (_instance == null)  
            {
                _instance = FindObjectOfType<EquipmentManager>();
                if (_instance != null)
                {
                    GameObject EM = Instantiate(Resources.Load<GameObject>("Game Control/EquipmentManager"));
                    _instance = EM.GetComponent<EquipmentManager>();
                }
            }

            return _instance;
        }
    }

    public List<GameObject> armas = new List<GameObject>();

    public void Awake()
    {
        DontDestroyOnLoad(this);
    }

    public void Update()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player");
     
            
        
    }
    public void AdicionarArma(string weaponName)
    {
        GameObject weaponGiven = Resources.Load<GameObject>("Armas/" + weaponName);
        armaControle playerWeapon = player.transform.GetChild(1).GetChild(0).GetComponent<armaControle>();

        if (!armas.Contains(weaponGiven))
        {
            armas.Add(weaponGiven);
        }
    }

    
}
