using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SnakeMovement : MonoBehaviour
{
    private bool isGameOver = false;

    [Header("Görseller")]
    public Sprite agizKapaliSprite;
    public Sprite agizAcikSprite;
    private SpriteRenderer spriteRenderer;

    [Header("Hareket Ayarları")]
    public float moveRate = 0.2f;
    private Vector2 direction = Vector2.right;
    private float timer;

    [Header("Yılan Parçaları")]
    public Transform bodyPrefab;
    private List<Transform> bodyParts = new List<Transform>();

    [Header("Yemek ve Skor")]
    public Transform food;

    public GameObject restartButton;
    public TMP_Text scoreText;
    private int score = 0;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Time.timeScale = 1f;
        isGameOver = false;
        restartButton.SetActive(false);
        scoreText.text = "Score: " + score;

        // HIZ AYARLARI 
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (currentSceneIndex == 1) // Level 2
        {
            moveRate = moveRate / 2f; // 2 kat hız
        }
        else if (currentSceneIndex == 2) // Level 3
        {
            moveRate = moveRate / 3f; // 3 kat hız
        }

        if (agizKapaliSprite != null)
            spriteRenderer.sprite = agizKapaliSprite;
    }

    void Update()
    {
        if (isGameOver) return;
        HandleInput();
        timer += Time.deltaTime;
        if (timer >= moveRate)
        {
            timer = 0f;
            Move();
        }
        CheckBounds();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.W) && direction != Vector2.down) direction = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.S) && direction != Vector2.up) direction = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.A) && direction != Vector2.right) direction = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.D) && direction != Vector2.left) direction = Vector2.right;
    }

    void Move()
    {
        for (int i = bodyParts.Count - 1; i > 0; i--)
        {
            // Kuyruk takibi: Her parça önündekinin yerini ve yönünü alır
            bodyParts[i].position = bodyParts[i - 1].position;
            bodyParts[i].rotation = bodyParts[i - 1].rotation;
        }
        // İlk parça kafanın yerine ve yönüne geçer
        if (bodyParts.Count > 0)
        {
            bodyParts[0].position = transform.position;
            bodyParts[0].rotation = transform.rotation;
        }
        // Kafayı yeni kareye taşı
        transform.position += (Vector3)direction;
        //  resmini döndür
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        CheckSelfCollision();
        CheckFoodCollision();
    }

    void CheckFoodCollision()
    {
        if (food == null) return;
        if (Vector2.Distance(transform.position, food.position) < 0.5f)
        {
            Grow();// Boyunu uzat
            MoveFood();// Yemeği rastgele yere taşı
            StopAllCoroutines();
            StartCoroutine(AgizAnimasyonu());// agiz kontrol

            int currentScene = SceneManager.GetActiveScene().buildIndex;

            // Level 1'den 2'ye 
            if (score >= 5 && currentScene == 0)
            {
                SceneManager.LoadScene(1);
            }
            // Level 2'den 3'e  
            else if (score >= 5 && currentScene == 1)
            {
                SceneManager.LoadScene(2);
            }
        }
    }

    IEnumerator AgizAnimasyonu()
    {
        if (spriteRenderer != null && agizAcikSprite != null)
        {
            spriteRenderer.sprite = agizAcikSprite;
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.sprite = agizKapaliSprite;
        }
    }

    void Grow()
    {
        Transform body = Instantiate(bodyPrefab);// Yeni bir gövde objesi yarat
        if (bodyParts.Count > 0)
        {
            body.position = bodyParts[bodyParts.Count - 1].position;
            body.rotation = bodyParts[bodyParts.Count - 1].rotation;
        }
        else
        {
            body.position = transform.position;
            body.rotation = transform.rotation;
        }
        bodyParts.Add(body);
        score++;
        scoreText.text = "Score: " + score;
    }

    void MoveFood()
    {
        int x = Random.Range(-8, 9);
        int y = Random.Range(-4, 5);
        food.position = new Vector3(x, y, 0);
        

    }

    void CheckBounds()
    {
        if (Mathf.Abs(transform.position.x) > 9 || Mathf.Abs(transform.position.y) > 5)
        {
            GameOver();
        }
    }

    void CheckSelfCollision()
    {
        for (int i = 0; i < bodyParts.Count; i++)
        {
            if (Vector2.Distance(transform.position, bodyParts[i].position) < 0.1f)
            {
                GameOver();
            }
        }
    }

    void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;
        restartButton.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}