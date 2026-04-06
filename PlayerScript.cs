using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    int lives = 3;
    float speed = 5.5f;
    string playerName = "Mariem";
    bool isAlive = true;

    void Start()
    {
        lives++;
        Debug.Log("Game starts !");
        Debug.Log("Player : " + playerName);
        Debug.Log("Lives : " + lives);
    }

    void Update()
    {
        // Movement
        if (Input.GetKey(KeyCode.RightArrow))
            transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
        if (Input.GetKey(KeyCode.LeftArrow))
            transform.position += new Vector3(-speed * Time.deltaTime, 0, 0);
        if (Input.GetKey(KeyCode.UpArrow))
            transform.position += new Vector3(0, speed * Time.deltaTime, 0);
        if (Input.GetKey(KeyCode.DownArrow))
            transform.position += new Vector3(0, -speed * Time.deltaTime, 0);

        // Boundaries
        if (transform.position.x >= 5)
            transform.position = new Vector3(5, transform.position.y, transform.position.z);
        if (transform.position.x <= -5)
            transform.position = new Vector3(-5, transform.position.y, transform.position.z);
        if (transform.position.y >= 5)
            transform.position = new Vector3(transform.position.x, 5, transform.position.z);
        if (transform.position.y <= -5)
            transform.position = new Vector3(transform.position.x, -5, transform.position.z);

        // Color change
        if (Input.GetKeyDown(KeyCode.Space))
            TurnRed();
        if (Input.GetKeyDown(KeyCode.R))
            TurnGreen();
        if (Input.GetKeyDown(KeyCode.B))
            TurnBlue();
    }

    void TurnRed()
    {
        GetComponent<Renderer>().material.color = Color.red;
        Debug.Log("Color changed to RED !");
    }

    void TurnGreen()
    {
        GetComponent<Renderer>().material.color = Color.green;
        Debug.Log("Color changed to GREEN !");
    }

    void TurnBlue()
    {
        GetComponent<Renderer>().material.color = Color.blue;
        Debug.Log("Color changed to BLUE !");
    }
}