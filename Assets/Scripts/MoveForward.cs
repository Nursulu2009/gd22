using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed = 40f;

    private GameManager gameManager;
    private float destroyZ = -10f; // точка за игроком

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        // движение только если игра не на паузе
        if (Time.timeScale > 0)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * speed);
        }

        // если животное пробежало игрока
        if (transform.position.z < destroyZ)
        {
            gameManager.LoseLife();
            Destroy(gameObject);
        }
    }
}
