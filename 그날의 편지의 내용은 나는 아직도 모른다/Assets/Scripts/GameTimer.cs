using TMPro;
using UnityEngine;
using UnityEngine.Events;

// 화면 구석 시계 (스테이지4). StartTimer() 로 시작, 목표 시각이 되면 onTimeUp.
// 대화나 편지를 보는 동안은 멈춘다.
public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance { get; private set; }

    public GameObject panel;
    public TMP_Text clock;
    public int startHour = 15, startMinute = 30;
    public int targetHour = 15, targetMinute = 42;
    public float realSecondsPerMinute = 5f;   // 실제 몇 초 = 게임 1분
    public UnityEvent onTimeUp = new UnityEvent();

    float minutes;
    bool running, started;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void StartTimer()
    {
        minutes = startHour * 60 + startMinute;
        running = started = true;
        panel.SetActive(true);
        Show();
    }

    public void Stop() => running = started = false;

    // 선택에 따라 시간을 더 쓰게 한다 (예: 붐비는 에스컬레이터).
    public void AddMinutes(float m)
    {
        minutes += m;
        Show();
    }

    public void RestartIfStarted()
    {
        if (started) StartTimer();
    }

    void Update()
    {
        if (!running || DialogueManager.IsOpen || LetterView.IsOpen || ChoiceUI.IsOpen || PasswordUI.IsOpen) return;
        minutes += Time.deltaTime / realSecondsPerMinute;
        Show();
        if (minutes < targetHour * 60 + targetMinute) return;
        running = false;
        onTimeUp.Invoke();
    }

    void Show()
    {
        int m = (int)minutes;
        clock.text = $"{m / 60:00}:{m % 60:00}";
    }
}
