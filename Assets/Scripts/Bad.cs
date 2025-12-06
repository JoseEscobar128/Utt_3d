using UnityEngine;

public class Bad : MonoBehaviour
{
    Animator animator;
    int hit;
    public Transform player;
    float move_speed, min_distance, max_distance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        move_speed = 1;
        min_distance = 1;
        max_distance = 10;

        animator = GetComponent<Animator>();

        hit = 3;
    }

    public void gotoBadIdle()
    {
        animator.SetInteger("badestado", 0);
    }

    // Update is called once per frame
    void Update()
    {
        //Calcular la distancia entre el jugador y el enemigo
        float distance = Vector3.Distance(player.position, transform.position);

        if (distance >= min_distance && distance <= max_distance)
        {
            //Mover el enemigo hacia el jugador
            transform.LookAt(player);
            //Mover el enemigo hacia adelante
            transform.position += transform.forward * move_speed * Time.deltaTime;
        }
    }

    public void gotoDestroy()
    {
        Destroy(gameObject);
    }

    public void hitMalo()
    {
        hit--;
        if (hit < 0)
        {
            animator.SetTrigger("badtrigger");
        }
    }
}
