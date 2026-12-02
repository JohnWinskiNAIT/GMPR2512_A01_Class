using UnityEngine;

public class Flames : MonoBehaviour
{
    [SerializeField] LayerMask mask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit2D[] hit;

        hit = Physics2D.RaycastAll(transform.position, transform.right, 5.0f, mask);
        
        foreach (RaycastHit2D element in hit)
        {
            Debug.Log(element.transform.name);
            if (element.transform.tag == "Player")
            {                
                element.transform.gameObject.BroadcastMessage("ResetPlayer", SendMessageOptions.DontRequireReceiver);
            }            
        }
    }
}
