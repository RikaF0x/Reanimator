using UnityEngine;

public class HiiiiScript : MonoBehaviour
{
    [SerializeField] private Animator myanimator;
    private readonly int _hi = Animator.StringToHash("Hiii");
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myanimator.SetTrigger(_hi);
        }
    }
}
