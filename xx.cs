using UnityEngine;
public class Player
{
    public int lives;
    public float speed;
    public string playerName;
    public bool isAlive;
}

public class xx : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player1 myPlayer1 = new Player1();
        myPlayer1.lives = 3;
        myPlayer1.speed = 5.5f;
        myPlayer1.playerName = "Mariem";


        Player2 myPlayer2 = new Player2();
        myPlayer1.lives = 5;
        myPlayer1.speed = 3.0f;
        myPlayer1.playerName = "Sara";

        Debug.Log("Game starts !");
        Debug.Log("Player : " + myPlayer1.playerName);
        Debug.Log("Lives : " + myPlayer2.lives);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
