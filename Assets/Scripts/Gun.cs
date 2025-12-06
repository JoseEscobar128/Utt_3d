using UnityEngine;

public class Gun : MonoBehaviour
{
    Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }
    
    public void gotoGunIdle()
    {
        animator.SetInteger("estados", 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
