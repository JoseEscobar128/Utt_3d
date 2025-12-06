using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Audio;

public class Player : MonoBehaviour
{
    //Movimiento Teclado
    CharacterController character;
    Vector3 moveInput;
    float walk_speed, run_speed, gravity_scale, jump_height;

    //Movimiento Mouse
    private new Transform camera;
    Vector2 sencibility;

    //Arma
    public GameObject gun;

    //Balas
    public GameObject[] array_balas;
    int num_balas;
    public TextMeshProUGUI texto_balas;
    public TextMeshProUGUI text_mensaje;
    int num_cargadores;

    //Raycast Objects
    float ray_distance, ray_distance_objects;
    RaycastHit hit, hit_objects;
    public GameObject bisagra;
    public Light foco;

    public GameObject llave;
    public Button newGameButton;
    private bool isAlive = true;

    private AudioSource audioSource;
    public AudioClip shootSound;
    public AudioClip enemyHitSound;
    public AudioClip openDoor;
    public AudioClip backgroundMusic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        if (backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.loop = true;
            audioSource.Play();
        }

        //Movimiento Teclado
        character = GetComponent<CharacterController>();
        moveInput = Vector3.zero;
        walk_speed = 2f;
        run_speed = 10f;
        gravity_scale = -20f;
        jump_height = 10f;

        //Movimiento Mouse
        camera = transform.Find("Main Camera");
        sencibility = new Vector2(2f, 2f);
        Cursor.lockState = CursorLockMode.Locked;

        //Inicialización de variables (Arma)
        num_balas = 5;
        num_cargadores = 5;
        texto_balas.SetText("" + num_cargadores);
        ray_distance = 20f;
        ray_distance_objects = 5f;

        PlayerPrefs.SetInt("hasKey", 0);
        llave.SetActive(false);
        if (newGameButton != null)
        {
            newGameButton.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {   
        if (!isAlive)
        {
            return; // No hacer nada si el jugador está muerto
        }
        //Movimiento Mouse
        float mouse_horizontal = Input.GetAxis("Mouse X");
        float mouse_vertical = Input.GetAxis("Mouse Y");

        if (mouse_horizontal != 0)
        {
            transform.Rotate(Vector3.up * sencibility * mouse_horizontal);
        }  
        
        if (mouse_vertical != 0)
        {
            float angle = (camera.localEulerAngles.x - mouse_vertical
            * sencibility.y + 360) % 360;
            if (angle > 180)
            {
                angle -= 360;
            }

            camera.localEulerAngles = Vector3.right * angle;
        }  

        //Movimiento con del teclado
        if (character != null && character.isGrounded)
        {
            moveInput = new Vector3(Input.GetAxis("Horizontal"),
            0f, Input.GetAxis("Vertical"));

            moveInput = Vector3.ClampMagnitude(moveInput, 1f);

            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                moveInput = transform.TransformDirection(moveInput * run_speed);
            }
            else
            {
                moveInput = transform.TransformDirection(moveInput * walk_speed);
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                moveInput.y = Mathf.Sqrt(jump_height * -2f * gravity_scale);
            }
        }

        //Arma Disparo
        if (Input.GetMouseButtonDown(0))
        {
            if (audioSource != null && shootSound != null)
            {
                audioSource.PlayOneShot(shootSound);
            }
            if (num_balas > 0)
            {
                num_balas--;
                array_balas[num_balas].SetActive(false);

                UnityEngine.Debug.Log("" + num_balas);
                gun.gameObject.GetComponent<Animator>().SetInteger("estados", 1);
            }
            else
            {
                if (num_cargadores > 0)
                {
                    num_cargadores--;
                    texto_balas.SetText("" + num_cargadores);

                    for (int x = 0; x < 5; x++)
                    {
                        array_balas[x].SetActive(true);
                    }

                    UnityEngine.Debug.Log("" + num_cargadores);
                    gun.gameObject.GetComponent<Animator>().SetInteger("estados", 2);
                    num_balas = 5;
                }
            }
        }

        //Raycast Disparo
        UnityEngine.Debug.DrawRay(camera.position, camera.forward * ray_distance, Color.red);

        if (Physics.Raycast(camera.position, camera.forward, out hit, ray_distance,
        LayerMask.GetMask("RayCast")))
        {
            if (hit.transform.gameObject.tag == "bad")
            {
                if (Input.GetMouseButtonDown(0))
                {
                    if (num_balas > 0)
                    {
                        hit.transform.gameObject.GetComponent<Animator>().SetInteger("badestado", 1);
                        hit.transform.gameObject.GetComponent<Bad>().hitMalo();
                        if (audioSource != null && enemyHitSound != null)
                        {
                            audioSource.PlayOneShot(enemyHitSound);
                        }
                    }
                }
                text_mensaje.gameObject.SetActive(true);
                text_mensaje.SetText("Bad");
            }
        }
        else
        {
            text_mensaje.gameObject.SetActive(false);
        }

        //Raycast Objetos
        if (Physics.Raycast(camera.position, camera.forward, out hit_objects,
                ray_distance_objects, LayerMask.GetMask("RayCast")))
        {
            if (hit_objects.transform.gameObject.tag == "apagador")
            {
                text_mensaje.gameObject.SetActive(true);
                text_mensaje.SetText("On/Off Light");

                if (Input.GetMouseButtonDown(0))
                {
                    Apagador apagador = hit_objects.transform.gameObject.GetComponent<Apagador>();
                    if (apagador != null)
                    {
                        apagador.ToggleLight();
                    }
                    else
                    {
                        UnityEngine.Debug.LogError("El objeto con tag 'apagador' no tiene el script Apagador");
                    }
                }
            }
            if (hit_objects.transform.gameObject.tag == "door")
            {
                text_mensaje.gameObject.SetActive(true);
                text_mensaje.SetText("Open Door");

                if (Input.GetMouseButtonDown(0))
                {
                    Door doorScript = hit_objects.transform.gameObject.GetComponent<Door>();
                    if (doorScript == null)
                    {
                        doorScript = hit_objects.transform.gameObject.GetComponentInParent<Door>();
                    }
                    if (doorScript != null)
                    {
                        doorScript.OpenDoor();
                        if (audioSource != null && openDoor != null)
                        {
                            audioSource.PlayOneShot(openDoor);
                        }
                    }
                    else
                    {
                        UnityEngine.Debug.LogError("El objeto con tag 'door' no tiene el script Door");
                    }
                }
            }
            if (hit_objects.transform.gameObject.tag == "specialdoor" && PlayerPrefs.GetInt("hasKey") == 1)
            {
                text_mensaje.gameObject.SetActive(true);
                text_mensaje.SetText("Open Special Door");

                if (Input.GetMouseButtonDown(0))
                {
                    Door doorScript = hit_objects.transform.gameObject.GetComponent<Door>();
                    if (doorScript == null)
                    {
                        doorScript = hit_objects.transform.gameObject.GetComponentInParent<Door>();
                    }
                    if (doorScript != null)
                    {
                        doorScript.OpenDoor();
                        if (audioSource != null && openDoor != null)
                        {
                            audioSource.PlayOneShot(openDoor);
                        }
                    }
                    else
                    {
                        UnityEngine.Debug.LogError("El objeto con tag 'specialdoor' no tiene el script Door");
                    }
                }
            }
        }
        else
        {
            text_mensaje.gameObject.SetActive(false);
        }


        moveInput.y += gravity_scale * Time.deltaTime;
        character.Move(moveInput * Time.deltaTime);      
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "bad")
        {
            Die();
            return;
        }
        if (other.gameObject.tag == "caragador")
        {
            num_cargadores += 1;
            texto_balas.SetText("" + num_cargadores);
            Destroy(other.gameObject);
        }

        if (other.gameObject.tag == "llave")
        {
            PlayerPrefs.SetInt("hasKey", 1);
            llave.SetActive(true);
            Destroy(other.gameObject);
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject != null && hit.gameObject.CompareTag("bad"))
        {
            Die();
        }
    }

    public void Die()
    {
        if (!isAlive) return;
        isAlive = false;

        // Desactivar control de movimiento
        if (character != null)
        {
            character.enabled = false;
        }

        // Mostrar botón de New Game
        if (newGameButton != null)
        {
            newGameButton.gameObject.SetActive(true);
        }
        else
        {
            UnityEngine.Debug.LogError("New Game Button no asignado en el Inspector");
        }

        // Liberar cursor para interactuar con la UI
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
