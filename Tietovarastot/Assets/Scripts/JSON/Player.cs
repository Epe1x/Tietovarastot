using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Health))]
public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private TextMeshProUGUI scoreText;

    private Health health;
    private Rigidbody rb;
    private int score = 0;

    public int CurrentHealth => health.CurrentHealth;
    public int CurrentScore => score;

    // Tiedosto Assets-kansiossa, jotta sen voi avata helposti editorissa
    public static string SavePath => Path.Combine(Application.dataPath, "playerData.json");

    private void Awake()
    {
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.freezeRotation = true;
    }

    private void Start()
    {
        Load();
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // Testinäppäimet
        if (kb.tKey.wasPressedThisFrame) TakeDamage(1);
        if (kb.hKey.wasPressedThisFrame) Heal(1);
        if (kb.yKey.wasPressedThisFrame) Save();
    }

    private void FixedUpdate()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // Liikkuminen WASD / nuolinäppäimet
        Vector3 dir = Vector3.zero;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) dir.z += 1;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) dir.z -= 1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) dir.x += 1;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) dir.x -= 1;

        Vector3 move = dir.normalized * moveSpeed;
        if (rb != null)
            rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);
        else
            transform.position += move * Time.fixedDeltaTime;
    }

    public void TakeDamage(int amount) => health.Modify(-amount);
    public void Heal(int amount) => health.Modify(amount);

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
        Debug.Log("Score: " + score);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";
    }

    public void Save()
    {
        PlayerData data = new PlayerData(this);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log("Tallennettu tiedostoon: " + SavePath);
    }

    public void Load()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            health.CurrentHealth = data.health;
            score = data.score;

            if (data.position != null && data.position.Length == 3)
            {
                transform.position = new Vector3(data.position[0], data.position[1], data.position[2]);
                if (rb != null) rb.position = transform.position;
            }

            Debug.Log("Tallennus ladattu: " + SavePath);
        }
        else
        {
            Debug.Log("Tallennustiedostoa ei löytynyt, aloitetaan alusta.");
            score = 0;
        }

        UpdateScoreUI();
    }
}
