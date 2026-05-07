using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] float timeToCompleteQuestion = 30f;
    [SerializeField] float timeToShowAnswerCorrect = 5f;
    float timerValue;

    public bool loadNextQuestion; // báo hiệu khi để chuyến sang câu hỏi mới
    public bool isAnsweringQuestion;
    public float fillFraction; // tính tỉ lệ thời gian để hiện thị UI



    void Update()
    {
        UpdateTimer();
    }

    public void CancelTimer() // ngắt timer khi người dùng chọn đáp án - updateTimer sẽ xử lý như thể hết giờ
    {
        timerValue = 0;
    }

    void UpdateTimer() // đếm ngược thời gian và chuyển trạng thái
    {
        timerValue -= Time.deltaTime; // đếm ngược thời gian, không phụ thuộc fps

        if (isAnsweringQuestion) // State: "đang trả lời câu hỏi" --> hết giờ --> chuyển sang state "Hiển thị câu trả lời"
        {
            if (timerValue > 0) // đang trong thời gian trả lời
            {
                fillFraction = timerValue / timeToCompleteQuestion; // tính tỷ lệ thời gian còn lại
            }
            else // hết thời gian chuyển sang state "Hiển thị câu trả lời"
            {
                isAnsweringQuestion = false;
                timerValue = timeToShowAnswerCorrect;
            }
        }
        else // State: "đang Hiển thị câu trả lời" --> hết giờ --> chuyển sang state "Hiển thị câu hỏi"
        {

            if (timerValue > 0) // đang trong thời gian hiện thị đáp án
            {
                fillFraction = timerValue / timeToShowAnswerCorrect;
            }
            else // hết tg hiển thị đáp án --> chuyển về hiển thị câu hỏi
            {
                isAnsweringQuestion = true;
                timerValue = timeToCompleteQuestion;
                loadNextQuestion = true;// bật cờ báo hiệu cho lớp khác biết là đến lúc gọi câu hỏi mới
            }
        }

        Debug.Log(isAnsweringQuestion + ": " + timerValue + " = " + fillFraction);
    }
}

// | Giai đoạn                | Điều gì xảy ra                                                       |
// | ------------------------ | -------------------------------------------------------------------- |
// | **Trả lời câu hỏi**      | Đếm ngược 30 giây, `fillFraction` tính theo `timeToCompleteQuestion` |
// | **Hết 30 giây**          | Chuyển sang hiển thị đáp án đúng (5 giây)                            |
// | **Hiển thị đáp án đúng** | Đếm 5 giây, tính `fillFraction` mới                                  |
// | **Hết 5 giây**           | Reset lại để hiện câu hỏi mới → `loadNextQuestion = true`            |
