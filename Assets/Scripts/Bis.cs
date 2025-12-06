using UnityEngine;

public class Bis : MonoBehaviour
{
    Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void gotoDoorIdle()
    {
        animator.SetInteger("doorestado", 2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
