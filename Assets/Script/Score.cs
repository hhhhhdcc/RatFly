using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public static Score instance;

    [Header("UI References")]
    public TextMeshProUGUI scoreText;      // Kéo Text điểm hiện tại
    public TextMeshProUGUI timeText;       // Kéo Text thời gian
    public TextMeshProUGUI bestScoreText;  // MỚI: Kéo Text điểm cao nhất vào đây

    [Header("Game Logic")]
    public RatController ratController;    // Kéo con chuột vào đây

    private float timer = 0f;
    private int currentBestScore = 0;      // Biến lưu điểm cao nhất tạm thời

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // 1. Lấy điểm cao nhất đã lưu trong máy (mặc định là 0 nếu chưa có)
        currentBestScore = PlayerPrefs.GetInt("BestScore", 0);

        // Hiển thị ra màn hình lúc đầu
        if (bestScoreText != null)
        {
            bestScoreText.text = "Best: " + currentBestScore.ToString();
        }
    }

    void Update()
    {
        // Kiểm tra an toàn
        if (ratController == null) return;

        // --- CẬP NHẬT ĐIỂM SỐ ---
        if (scoreText != null)
        {
            scoreText.text = ratController.score.ToString();
        }

        // --- XỬ LÝ LƯU ĐIỂM CAO NHẤT (BEST SCORE) ---
        // Nếu điểm hiện tại LỚN HƠN điểm cao nhất đã lưu
        if (ratController.score > currentBestScore)
        {
            currentBestScore = ratController.score; // Cập nhật biến tạm

            // Lưu ngay vào máy
            PlayerPrefs.SetInt("BestScore", currentBestScore);
            PlayerPrefs.Save(); // Đảm bảo lưu chắc chắn

            // Cập nhật UI Best Score ngay lập tức
            if (bestScoreText != null)
            {
                bestScoreText.text = "Best: " + currentBestScore.ToString();
            }
        }

        // --- CẬP NHẬT THỜI GIAN ---
        // Logic: Chỉ chạy khi ĐÃ CLICK START (isStart) và CHƯA CHẾT (!isGameOver)
        if (ratController.isStart && !ratController.isGameOver)
        {
            timer += Time.deltaTime;
        }

        // Hiển thị thời gian
        if (timeText != null)
        {
            int minutes = Mathf.FloorToInt(timer / 60);
            int seconds = Mathf.FloorToInt(timer % 60);
            timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
}