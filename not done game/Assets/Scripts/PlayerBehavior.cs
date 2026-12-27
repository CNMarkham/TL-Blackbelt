using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerBehavior : MonoBehaviour
{
    public GameObject[] randomizedSpawn;
    public bool touching;
    public GameObject powerupPity;
    public int pity;
    public GameObject smth;
    GameObject[] passableWall;
    public GameObject powerupAura;
    public int NumberofBoxes;
    public int Health;
    public Rigidbody2D rb;
    public bool gravity;
    public float moveSpeed;
    public GameObject CollisionSmth;
    public bool CollisionTouching;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        passableWall = GameObject.FindGameObjectsWithTag("passable wall");
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (touching == true)
            {
                if (smth.CompareTag("itembox"))
                {
                    Destroy(smth);
                    pity += 1;
                    randomSpawn();
                }

                if (smth.CompareTag("powerup"))
                {
                    for (int i = 0; i < passableWall.Length; i++)
                    {
                        Destroy(passableWall[i]);
                    }
                    Destroy(smth);
                    pity = 0;
                    Instantiate(powerupAura, transform.position, transform.rotation);
                }

                if (smth.CompareTag("Exit"))
                {
                    SceneManager.LoadScene(1);
                }

                if (smth.CompareTag("enemy"))
                {
                    Health = -1;
                }

                if (smth.CompareTag("GravitySwitch") && gravity == true)
                {
                    rb.gravityScale = 0;
                    gravity = false;
                }
                else if (smth.CompareTag("GravitySwitch") && gravity == false)
                {
                    rb.gravityScale = 1;
                    gravity = true;
                }
            }
        }
        if (gravity == true)
        {
            if (CollisionTouching == true && CollisionSmth.CompareTag("wall"))
            {
                if (Input.GetKeyDown(KeyCode.W))
                    for (int i = 0; i < 20; i++)
                    {
                        Invoke("jump", 0.1f);
                    }
            }
        }
        if (gravity == false)
        {
            float vertical = Input.GetAxisRaw("Vertical");
            transform.position += Vector3.up * vertical * moveSpeed * Time.deltaTime;
        }
        float horizontal = Input.GetAxisRaw("Horizontal");
        transform.position += Vector3.right * horizontal * moveSpeed * Time.deltaTime;

        if (Health == 0)
        {
            SceneManager.LoadScene(1);
        }
        if (pity == NumberofBoxes)
        {
            pity = 0;
            pitySpawn();
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        smth = other.gameObject;
        touching = true;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        smth = null;
        touching = false;
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        CollisionSmth = other.gameObject;
        CollisionTouching = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        CollisionSmth = null;
        CollisionTouching = false;
    }
    void randomSpawn()
    {
        if (randomizedSpawn.Length == 0) return;

        int randomIndex = Random.Range(0, randomizedSpawn.Length);

        if (randomizedSpawn[randomIndex] != null)
        {
            Vector3 OffsetZ = new Vector3(0, 0, -1);
            GameObject powerup = randomizedSpawn[randomIndex];
            Instantiate(powerup, transform.position + OffsetZ, transform.rotation);
        }
    }
    void pitySpawn()
    {
        Vector3 OffsetZ = new Vector3(0, 0, -1);
        Instantiate(powerupPity, transform.position + OffsetZ, transform.rotation);
    }
    void jump()
    {
        {
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;
        }
    }
}