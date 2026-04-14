using UnityEngine;
public class test : MonoBehaviour
{
    int price = 40;
    int speed = 60;
    float space = 145;
    string House = " Mariem's House";
    bool valid = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int reduction = price - 50;
        Debug.Log(House + " is for Sale Now ");
        Debug.Log(" the price is :" + price + " with a space :" + space);
        Debug.Log(" if u buy this House before : 12/04/2016");
        Debug.Log(" u gonna have a reduction ; and the price gonna be :" + reduction);
        Debug.Log("Try to relocate the House");



        PlayerData myPlayer1 = new PlayerData("Mariem", 3, 5.5f);
        PlayerData myPlayer2 = new PlayerData("Sara", 5, 3.0f);
        Debug.Log(myPlayer1.playerName + " - lives: " + myPlayer1.lives);
        Debug.Log(myPlayer2.playerName + " - lives: " + myPlayer2.lives);

        Enemy myEnemy = new Enemy("Goblin", 2, 25);
        myEnemy.Attack();
        myEnemy.TakeDamage(10);
    }

  //  Update is called once per frame
    void Update()
    {   // mouvement
        if (Input.GetKey(KeyCode.RightArrow))
            transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
        if (Input.GetKey(KeyCode.LeftArrow))
            transform.position += new Vector3(-speed * Time.deltaTime, 0, 0);
        if (Input.GetKey(KeyCode.UpArrow))
            transform.position += new Vector3(0, speed * Time.deltaTime, 0);
        if (Input.GetKey(KeyCode.DownArrow))
            transform.position += new Vector3(0, -speed * Time.deltaTime, 0);


        // boundries
        if (transform.position.x >= 6)
            transform.position = new Vector3(6, transform.position.y, transform.position.z);
        if (transform.position.x <= -5)
            transform.position = new Vector3(-5, transform.position.y, transform.position.z);
        if (transform.position.y >= 5)
            transform.position = new Vector3(transform.position.x, 5, transform.position.z);
        if (transform.position.y <= -5)
            transform.position = new Vector3(transform.position.x, -5, transform.position.z);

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
    public class PlayerData   // blueprint
    {
        public int lives;
        public float speed;
        public string playerName;
        //  public int damage;

        public PlayerData(string name, int playerLives, float playerSpeed)
        {
            playerName = name;
            lives = playerLives;
            speed = playerSpeed;
        }
        public PlayerData(string playerName, int lives)
        {
            this.playerName = playerName;
            this.lives = lives;
        }
    }
    public class Enemy : PlayerData, IDamageable
    {
       
        public int damage; // ← declare here
        public int amount;
        
        public Enemy(string name, int lives, int damage) : base(name, lives)
        {
            this.damage = damage;
        }

        public void Attack()
        {
             
            Debug.Log(playerName + "EnemyName attacks for " + damage);

        }
        public void TakeDamage(int amount) // ✅
        {
            lives = lives - amount;
            Debug.Log(" the result :" + lives );
            if ( lives <= 0 ) 
                Debug.Log("\"Goblin is dead !\"\r\n"); 


        }

    }

}

public interface IDamageable
{
    void TakeDamage(int amount);
}

