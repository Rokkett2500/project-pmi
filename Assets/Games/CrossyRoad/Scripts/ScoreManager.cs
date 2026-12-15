using UnityEngine;
using TMPro;

// Mengatur skor: 1 poin untuk setiap baris baru yang berhasil dilewati,
// menyimpan skor tertinggi, dan menampilkannya saat karakter mati.
namespace CrossyRoad
{
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("HUD saat bermain (opsional)")]
    [SerializeField] private TMP_Text liveScoreText;

    [Header("Panel Game Over")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private GameObject newRecordLabel; // opsional, tampil kalau pecah rekor

    private const string HighScoreKey = "HighScore";

    private int score;
    private int highScore;

    public int Score => score;
    public int HighScore => highScore;

    private void Awake()
    {
        Instance = this;
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        UpdateLiveText();
    }

    // Dipanggil GameManager.NewLevel()
    public void ResetScore()
    {
        score = 0;
        if (newRecordLabel != null) newRecordLabel.SetActive(false);
        UpdateLiveText();
    }

    // Dipanggil GameManager.Update() setiap karakter berhasil melangkah.
    // row = posisi baris karakter (characterPos.y). Skor hanya naik kalau
    // karakter mencapai baris yang lebih jauh dari sebelumnya.
    public void ReportProgress(int row)
    {
        int progress = Mathf.Max(0, row);
        if (progress > score)
        {
            score = progress;
            UpdateLiveText();
        }
    }

    // Dipanggil GameManager.Die()
    public void ShowGameOver()
    {
        bool isNewRecord = score > highScore;
        if (isNewRecord)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        if (finalScoreText != null) finalScoreText.text = "Skor: " + score;
        if (highScoreText != null) highScoreText.text = "Skor Tertinggi: " + highScore;
        if (newRecordLabel != null) newRecordLabel.SetActive(isNewRecord);
    }

    private void UpdateLiveText()
    {
        if (liveScoreText != null) liveScoreText.text = score.ToString();
    }
}
}