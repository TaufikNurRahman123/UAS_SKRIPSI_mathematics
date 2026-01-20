using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    [Header("Player Status")]
    [SerializeField] private int maxHealth = 1;
    public int currHealth { get; private set; }
    public int totalQuiz = 0;

    [Header("Components")]
    private Animator playerAnim;
    public Checkpoint checkpoint;

    [Header("Finish Settings")]
    [SerializeField] private GameObject finishCanvas;
    [SerializeField] private string finishLevel;

    private const int REQUIRED_QUIZZES = 5;

    void Awake()
    {
        currHealth = maxHealth;
        playerAnim = GetComponent<Animator>();
    }

    /// <summary>
    /// Respawns player if health reaches zero.
    /// </summary>
    public void Respawn()
    {
        if (currHealth <= 0)
        {
            checkpoint?.RespawnCheck();
            currHealth = maxHealth;
            playerAnim?.SetBool("die", false);
        }
    }

    /// <summary>
    /// Handles level completion logic.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Finish")) return;

        if (totalQuiz < REQUIRED_QUIZZES)
        {
            Debug.Log("Belum menyelesaikan semua kuis.");
            return;
        }

        switch (finishLevel)
        {
            case "Level1":
                SaveManager.instance.isLevel1Complete = true;
                break;
            case "Level2":
                SaveManager.instance.isLevel2Complete = true;
                break;
            case "Level3":
                SaveManager.instance.isLevel3Complete = true;
                break;
            case "Level4":
                SaveManager.instance.isLevel4Complete = true;
                break;
            case "Level5":
                SaveManager.instance.isLevel5Complete = true;
                SaveManager.instance.isLevelDone = true;
                break;
            default:
                Debug.LogWarning($"Level '{finishLevel}' tidak dikenali!");
                return;
        }

        SaveManager.instance.Save();
        finishCanvas?.SetActive(true);

        Debug.Log($"Level {finishLevel} selesai!");
    }

    /// <summary>
    /// Mengurangi nyawa pemain.
    /// </summary>
    public void TakeDamage(int amount)
    {
        currHealth -= amount;
        if (currHealth <= 0)
        {
            currHealth = 0;
            playerAnim?.SetBool("die", true);
            Invoke(nameof(Respawn), 1.5f); // Delay respawn
        }
    }

    /// <summary>
    /// Menambah progress quiz pemain.
    /// </summary>
    public void AddQuizProgress(int amount = 1)
    {
        totalQuiz += amount;
        if (totalQuiz > REQUIRED_QUIZZES)
            totalQuiz = REQUIRED_QUIZZES;

        Debug.Log($"Kuis diselesaikan: {totalQuiz}/{REQUIRED_QUIZZES}");
    }
}
