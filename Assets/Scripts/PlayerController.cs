using UnityEngine;
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 10f; // скорость игрока
    [SerializeField] private float xRange = 10f; // половина ширины коридора
    private float horizontalInput;
    public GameObject projectilePrefab;

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * speed * Time.deltaTime);

        // Левая граница
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        // Стрельба морковкой при нажатии клавиши F
        if (Input.GetKeyDown(KeyCode.F)) // KeyCode.F — клавиша F
        {
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }
    }
}