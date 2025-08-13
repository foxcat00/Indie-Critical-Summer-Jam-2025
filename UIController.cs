using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventory = GameObject.FindWithTag("Player").GetComponent<PlayerInventory>();
    }

    public Image redKeyImage;
    public Image blueKeyImage;

    PlayerInventory inventory;


    // Update is called once per frame
    void Update()
    {
        redKeyImage.gameObject.SetActive(inventory.GetValue("Red Key"));
        blueKeyImage.gameObject.SetActive(inventory.GetValue("Blue Key"));
    }
}
