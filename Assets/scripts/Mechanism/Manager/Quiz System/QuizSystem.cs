using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public class QuizData
{
    public string question;
    public string answer;
}

public class QuizSystem : MonoBehaviour
{
    [Header("Quiz System")]
    public GameObject quizPanel;
    public GameObject quizTrigger;
    public GameObject rightAnswerImage;
    public GameObject wrongAnswerImage;
    [SerializeField] private Button submitButton;
    public float textDuration = 1f;
    public LeanTweenType easingType = LeanTweenType.easeOutBack;

    [Header("Wrong Counter")]
    [SerializeField] private int wrongCounter;
    [SerializeField] private string wrongCounterLevel;

    [Header("Inputfield Settings")]
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TextMeshProUGUI answerText;

    [Header("Script Reference")]
    public PlayerController playerController;
    public Quiz quizScript;
    public Timer timer;

    [Header("UI Settings")]
    [SerializeField] private GameObject joystick;

    [Header("Audio Clip")]
    [SerializeField] private AudioClip rightAnswerClip;
    [SerializeField] private AudioClip wrongAnswerClip;

    [Header("Quiz List")]
    public List<QuizData> quizList = new List<QuizData>();

    private QuizData currentQuiz;

    // -------------------------------------------------------------------

    void Start()
    {
        ValidateReferences();
        SetRandomQuiz();
        TimerSet();
    }

    private void ValidateReferences()
    {
        if (inputField == null) Debug.LogWarning("⚠️ InputField belum di-assign di Inspector!");
        if (answerText == null) Debug.LogWarning("⚠️ AnswerText belum di-assign di Inspector!");
        if (submitButton == null) Debug.LogWarning("⚠️ SubmitButton belum di-assign di Inspector!");
        if (timer == null) Debug.LogWarning("⚠️ Timer belum di-assign di Inspector!");
        if (playerController == null) Debug.LogWarning("⚠️ PlayerController belum di-assign di Inspector!");
    }

    private void TimerSet()
    {
        if (timer != null)
        {
            timer.isRunning = true;
            Time.timeScale = 1;
        }
    }

    private void SetRandomQuiz()
    {
        if (quizList == null || quizList.Count == 0)
        {
            Debug.LogWarning("❌ Quiz list kosong! Tambahkan pertanyaan di Inspector.");
            return;
        }

        int index = Random.Range(0, quizList.Count);
        currentQuiz = quizList[index];

        if (answerText != null)
            answerText.text = currentQuiz.question;

        if (inputField != null)
        {
            inputField.text = "";
            inputField.ActivateInputField();
        }
    }

    // -------------------------------------------------------------------

    public void CheckAnswer()
    {
        if (inputField == null || currentQuiz == null) return;

        string userInput = inputField.text.Trim();

        if (userInput.Equals(currentQuiz.answer, System.StringComparison.OrdinalIgnoreCase))
        {
            TrueAnswer();
        }
        else
        {
            WrongAnswer();
        }
    }

    private void TrueAnswer()
    {
        if (rightAnswerImage != null)
            rightAnswerImage.SetActive(true);

        StartCoroutine(DeactivateQuizPanelWithDelay());

        if (quizTrigger != null)
            Destroy(quizTrigger);

        if (rightAnswerImage != null)
        {
            LeanTween.scale(rightAnswerImage, new Vector3(0.7f, 0.7f, 0.7f), 1.3f)
                .setEase(easingType)
                .setOnComplete(() =>
                {
                    if (quizPanel != null) Destroy(quizPanel);
                    if (quizScript != null) Destroy(quizScript);
                });
        }

        if (playerController != null)
            playerController.enabled = true;

        if (submitButton != null)
            submitButton.interactable = false;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            PlayerStatus playerStatus = player.GetComponent<PlayerStatus>();
            if (playerStatus != null)
            {
                playerStatus.totalQuiz += 1;
                if (timer != null) timer.isRunning = false;
                if (joystick != null) joystick.SetActive(true);
            }
        }

        // Play correct sound
        if (AudioManager.instance != null && rightAnswerClip != null)
            AudioManager.instance.PlaySound(rightAnswerClip);
    }

    private void WrongAnswer()
    {
        if (wrongAnswerImage == null)
        {
            Debug.LogWarning("⚠️ WrongAnswerImage belum di-assign!");
            return;
        }

        wrongAnswerImage.SetActive(true);

        if (submitButton != null)
            submitButton.interactable = false;

        LeanTween.scale(wrongAnswerImage, new Vector3(0.7f, 0.7f, 0.7f), 1.3f)
            .setEase(easingType)
            .setOnComplete(() =>
            {
                wrongCounter++;
                WrongCounter();

                LeanTween.scale(wrongAnswerImage, Vector3.zero, 1.3f)
                    .setEase(easingType)
                    .setOnComplete(() =>
                    {
                        if (submitButton != null)
                            submitButton.interactable = true;
                    });
            });

        // Play wrong sound
        if (AudioManager.instance != null && wrongAnswerClip != null)
            AudioManager.instance.PlaySound(wrongAnswerClip);
    }

    private void WrongCounter()
    {
        if (SaveManager.instance == null) return;

        switch (wrongCounterLevel)
        {
            case "Level1": SaveManager.instance.totalWrong1 = wrongCounter; break;
            case "Level2": SaveManager.instance.totalWrong2 = wrongCounter; break;
            case "Level3": SaveManager.instance.totalWrong3 = wrongCounter; break;
            case "Level4": SaveManager.instance.totalWrong4 = wrongCounter; break;
            case "Level5": SaveManager.instance.totalWrong5 = wrongCounter; break;
            default:
                Debug.LogWarning("⚠️ Nama level salah di WrongCounter!");
                return;
        }

        SaveManager.instance.Save();
    }

    private IEnumerator DeactivateQuizPanelWithDelay()
    {
        yield return new WaitForSeconds(1.4f);
        if (quizPanel != null)
            quizPanel.SetActive(false);
    }

    // -------------------------------------------------------------------
    // 🧹 Cleanup (fix untuk error “Some objects were not cleaned up…”)
    private void OnDestroy()
    {
        LeanTween.cancel(gameObject);
        StopAllCoroutines();
        Debug.Log("✅ QuizSystem cleaned up properly on scene close.");
    }
}
