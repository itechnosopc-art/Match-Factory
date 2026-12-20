using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using System;
using System.Collections;
using Application = UnityEngine.Application;

public class GameManager : MonoBehaviour
{
    public GameObject retryPanel, winPanel, startPanel, commingSoonPanel, gamePanel;
    public Text levelText, timeText;
    private bool isWin, isRetry;

    // TimeUp Slider
    public Slider slider;
    public float levelTime;
    public GameObject blockMouseInput;
    private int levelNo;
    public Animator toast;

    void Awake()
    {
        Application.targetFrameRate = 60;
        levelNo = PlayerPrefs.GetInt("Level", 1);

        levelText.text = "Level " + levelNo.ToString();

        StartCoroutine(DecreaseSliderValue());
    }

    IEnumerator DecreaseSliderValue()
    {
        float startValue = 10f; // Starting value of the slider
        float endValue = 0f;    // Ending value of the slider

        float startTime = Time.time;

        while (Time.time - startTime < levelTime)
        {
            float t = (Time.time - startTime) / levelTime;
            float value = Mathf.Lerp(startValue, endValue, t);
            slider.value = value;

            // Update the text to show remaining time
            float remainingTime = levelTime - (Time.time - startTime);
            int minutes = Mathf.FloorToInt(remainingTime / 60);
            int seconds = Mathf.FloorToInt(remainingTime % 60);
            string timeString = string.Format("{0:0}:{1:00}", minutes, seconds);
            timeText.text = timeString;

            yield return null;
        }

        // Ensure the slider is set to the exact end value
        slider.value = endValue;

        if (slider.value == 0)
        {
            Retry();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            Time.timeScale = 1;
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            PlayerPrefs.DeleteAll();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            PlayerPrefs.SetInt("Level", levelNo + 1);

            PlayerPrefs.SetString("CanIncrListIndex", "True");
            PlayerPrefs.SetString("CanShuffle", "True");

            SceneManager.LoadScene(0);
        }
    }

    public void Retry()
    {
        if (isWin)
            return;

        isRetry = true;
        Invoke("InvokeRetryGame", .5f);
    }

    private void InvokeRetryGame()
    {
        print("Failed");
        AudioManager.Instance.Play("Retry");
        retryPanel.SetActive(true);
        retryPanel.transform.DOScale(new Vector3(1, 1, 1), .5f);
    }

    public void Reload()
    {
        AudioManager.Instance.Play("Click");

        AdsManager.Instance.ShowInterstitialAd();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void StartGame()
    {
        AudioManager.Instance.Play("Click");
        blockMouseInput.SetActive(false);
        startPanel.SetActive(false);
        gamePanel.SetActive(true);
    }

    public void Win()
    {
        if (isRetry)
            return;

        isWin = true;
        Invoke("InvokeWinGame", 1);
    }

    private void InvokeWinGame()
    {
        print("Win");
        AudioManager.Instance.Play("Win");

        if (SceneManager.GetActiveScene().buildIndex < 49)
        {
            winPanel.SetActive(true);
            winPanel.transform.DOScale(new Vector3(1, 1, 1), .5f);
        }
        else
        {
            commingSoonPanel.SetActive(true);
            commingSoonPanel.transform.DOScale(new Vector3(1, 1, 1), .5f);
        }
    }

    public void Next()
    {
        AudioManager.Instance.Play("Click");

        AdsManager.Instance.ShowInterstitialAd();

        PlayerPrefs.SetInt("Level", levelNo + 1);

        PlayerPrefs.SetString("CanIncrListIndex", "True");
        PlayerPrefs.SetString("CanShuffle", "True");

        SceneManager.LoadScene(0);
    }

    public void SoundToggle()
    {
        AudioManager.Instance.Play("Click");
        AudioManager.Instance.SoundToggle();
    }

    public void ResetGame()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(0);
    }

    public void ShowRewardVideo()
    {
        AdsManager.Instance.ShowRewardedAd();
    }

    public void OpenScene(int index)
    {
        AudioManager.Instance.Play("Click");
        SceneManager.LoadScene(index);
    }

    public void SkipLevel()
    {
        CoinsManager coinsManager = FindObjectOfType<CoinsManager>();

        if (coinsManager.collectedMoney >= 100)
        {
            coinsManager.LessMoney(100);
            Next();
        }
        else
            toast.SetTrigger("Toast");
    }
}
