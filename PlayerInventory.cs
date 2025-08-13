using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    Dictionary<string, bool> inventory;
    public GameObject axeGO;
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventory = new Dictionary<string, bool>();
        inventory.Add("Red Key", false);
        inventory.Add("Blue Key", false);
        inventory.Add("Green Key", false);
        inventory.Add("Purple Key", false);
        inventory.Add("Axe", false);
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void AddItem(string key)
    {
        bool val;
        if (inventory.TryGetValue(key, out val))
        {
            inventory[key] = true;
        }
        else
        {
            inventory.Add(key, true);
        }
        if(key == "Axe")
        {
            axeGO.SetActive(true);
            animator.SetBool("WeaponEquipped", true);
        }
    }

    public void RemoveItem(string key)
    {
        bool val;
        if (inventory.TryGetValue(key, out val))
        {
            inventory[key] = false;
        }
        else
        {
            inventory.Add(key, false);
        }
    }

    public bool GetValue(string key)
    {
        return inventory[key];
    }
}
