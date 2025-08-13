using UnityEngine;

public class Powerup : MonoBehaviour
{
    //public int powerupID;
    public string itemName;
    public Collider collider;
    public Transform itemTransform;
    public float rotateSpeed;
    public float floatSpeed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = GetComponentInChildren<Collider>();
        itemTransform = GetComponentInChildren<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        //fancy animation logic here
        transform.Rotate(Vector3.up * rotateSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);
        if (other.tag == "Player")
        {
            Debug.Log("Triggered");
            if(other.GetComponent<PlayerInventory>() != null)
            {
                other.GetComponent<PlayerInventory>().AddItem(itemName);
                Destroy(this.gameObject);
            }
        }
    }

}
