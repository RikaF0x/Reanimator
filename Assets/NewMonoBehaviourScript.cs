using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Animator myanimator;
    private readonly int _jump = Animator.StringToHash("Jump");

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            myanimator.SetTrigger(_jump);
        }
    }
}
