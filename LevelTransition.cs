using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTransition : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        endTrigger = GetComponent<SphereCollider>();
    }

    SphereCollider endTrigger;
    public int nextSceneIndex;

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        //goto next scene
        SceneManager.LoadScene(nextSceneIndex);
    }
}
