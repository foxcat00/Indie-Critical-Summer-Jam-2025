using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerActions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!inventory.GetValue("Axe"))
        {
            playerGO.transform.localPosition = punchPos;
        }
        else
        {
            playerGO.transform.localPosition = axePos;

        }
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
        {
            playerGO.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);
        }
    }

    public Animator animator;
    public GameObject playerGO;
    public Vector3 punchPos;
    public Vector3 axePos;
    public PlayerInventory inventory;
    public AudioSource audioSource;
    public AudioCollection collection;

    public void OnInteract(InputValue value)
    {
        Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * 4f, Color.yellow);
        Debug.Log("Interact");
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, 4f))

        {
            if(hit.collider.gameObject.GetComponent<Interactible>() == null)
            {
                if (hit.collider.gameObject.GetComponentInParent<Interactible>() != null)
                {
                    hit.collider.gameObject.GetComponentInParent<Interactible>().Interact();
                }
            }
            if (hit.collider.gameObject.GetComponent<Interactible>() != null)
            {
                hit.collider.gameObject.GetComponent<Interactible>().Interact();
            }
        }
    }

    public void OnAttack(InputValue value)
    {
        //do an attack
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
        {
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * 6f, Color.yellow);
            Debug.Log("Attack");
            animator.SetTrigger("Attack");
            if (inventory.GetValue("Axe"))
            {
                //playerGO.transform.Rotate(Vector3.up * 90f);
            }
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, 6f))
            {
                Debug.Log(hit.collider.gameObject.name);
                if (hit.collider.gameObject.GetComponent<EnemyController>() == null)
                {
                    Debug.Log("Enemy Controller is null");
                }
                if (hit.collider.gameObject.GetComponent<EnemyController>() != null)
                {
                    Debug.Log("Enemy Controller is not null");
                    hit.collider.gameObject.GetComponent<EnemyController>().TakeDamage(GetComponent<PlayerStatistics>().attackDamage());
                    audioSource.PlayOneShot(collection.collection[1]);
                }
            }
        }
        
    }
}
