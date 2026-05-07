using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using TMPro;
// using UnityEngine.UI;

public class Quiz : MonoBehaviour
{
    [Header("Questions")]
    [SerializeField] TextMeshProUGUI questionText;
    [SerializeField] List<QuestionSO> questions = new List<QuestionSO>();
    QuestionSO currentQuestion;

    [Header("Answers")]
    [SerializeField] GameObject[] answerButtons;
    int indexAnswerCorrect;
    bool hasAnsweredEarly = true;

    [Header("Button Colors")]
    [SerializeField] Sprite defaultAnswerSprite;
    [SerializeField] Sprite correctAnswerSprite;
    [SerializeField] Sprite wrongAnswerSprite;

    [Header("Timer")]
    [SerializeField] Image timerImage;
    Timer timer;

    [Header("Scoring")]
    [SerializeField] TextMeshProUGUI scoreText;
    ScoreKeeper scoreKeeper;

    [Header("ProgressBar")]
    [SerializeField] Slider progressBar;

    public bool isComplete;

    void Awake()
    {
        timer = FindAnyObjectByType<Timer>();
        scoreKeeper = FindAnyObjectByType<ScoreKeeper>();
        progressBar.maxValue = questions.Count;
        progressBar.value = 0;

    }

    void Update()
    {
        timerImage.fillAmount = timer.fillFraction;
        if (timer.loadNextQuestion)// báo hiệu load câu mới
        {
            if (progressBar.value == progressBar.maxValue)
            {
                isComplete = true;
                return;
            }
            hasAnsweredEarly = false;// trả về mặc định --> chưa chọn đáp án
            GetNextQuestions(); // load câu mới
            timer.loadNextQuestion = false; // báo hiệu load về măc định 
        }
        else if (!hasAnsweredEarly && !timer.isAnsweringQuestion)
        {
            DisplayAnswers(-1);
            SetButtonState(false);
        }
    }

    void GetNextQuestions() // hiện thị câu hỏi + đáp án mới
    {


        if (questions.Count > 0)
        {
            SetButtonState(true); // đăt state button về mặc định ( có thể nhấn được)
            SetDefaultButtonSprire(); // đặt sprite button về mặc định
            GetRamDomQuestion();
            DisplayQuestions(); // hiển thị câu hỏi    
            progressBar.value++;
            scoreKeeper.IncrementQuestionsSeem();
        }


    }

    private void GetRamDomQuestion()
    {
        int index = Random.Range(0, questions.Count);
        currentQuestion = questions[index];
        if (questions.Contains(currentQuestion))
        {
            questions.Remove(currentQuestion);
        }

    }

    private void SetDefaultButtonSprire() // đặt sprite button về mặc định
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            Image buttonImg = answerButtons[i].GetComponent<Image>();
            buttonImg.sprite = defaultAnswerSprite;
        }
    }

    void DisplayQuestions() // hiển thị câu hỏi + đáp án
    {
        questionText.text = currentQuestion.GetQuestion();
        for (int i = 0; i < answerButtons.Length; i++)
        {
            TextMeshProUGUI buttonText = answerButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            buttonText.text = currentQuestion.GetAnswer(i);
        }
    }

    public void OnAnswerSelected(int index) // kiểm tra đáp án đúng - sai
    {
        hasAnsweredEarly = true;
        DisplayAnswers(index);
        SetButtonState(false);
        timer.CancelTimer();
        scoreText.text = "Score: " + scoreKeeper.CalculateScore() + "%";


    }

    void DisplayAnswers(int index)
    {
        Image buttonImageCorrect;
        Image buttonImageWrong;

        if (index == currentQuestion.GetCorrectAnswerIndex())
        {

            questionText.text = "Correct!";
            buttonImageCorrect = answerButtons[index].GetComponent<Image>();
            buttonImageCorrect.sprite = correctAnswerSprite;
            scoreKeeper.IncrementCorrectAnswers();
        }
        else
        {
            indexAnswerCorrect = currentQuestion.GetCorrectAnswerIndex();
            if (index >= 0 && index < answerButtons.Length)
            {

                questionText.text = "The correct answer is: \n" + currentQuestion.GetAnswer(indexAnswerCorrect);
                buttonImageWrong = answerButtons[index].GetComponent<Image>();
                buttonImageWrong.sprite = wrongAnswerSprite;
            }
            else
            {

                questionText.text = "Too tough? The correct answer is: \n" + currentQuestion.GetAnswer(indexAnswerCorrect);
            }

            buttonImageCorrect = answerButtons[indexAnswerCorrect].GetComponent<Image>();
            buttonImageCorrect.sprite = correctAnswerSprite;
        }
    }

    void SetButtonState(bool state)
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            Button button = answerButtons[i].GetComponent<Button>();
            button.interactable = state;
        }
    }
}
