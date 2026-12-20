using DG.Tweening;
using UnityEngine;

public class CoinsAnimation : MonoBehaviour
{
    [SerializeField] private GameObject pileOfCoins;
    private Vector2[] initialPos;
    private Quaternion[] initialRotation;
    [SerializeField] private int coinsAmount;

    void Start()
    {             
        initialPos = new Vector2[coinsAmount];
        initialRotation = new Quaternion[coinsAmount];
        
        for (int i = 0; i < pileOfCoins.transform.childCount; i++)
        {
            initialPos[i] = pileOfCoins.transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition;
            initialRotation[i] = pileOfCoins.transform.GetChild(i).GetComponent<RectTransform>().rotation;
        }

        CountCoins();
    }


    public void CountCoins()
    {
        pileOfCoins.SetActive(true);
        var delay = 0f;

        for (int i = 0; i < pileOfCoins.transform.childCount; i++)
        {
            pileOfCoins.transform.GetChild(i).DOScale(1f, 0.3f).SetDelay(delay).SetEase(Ease.OutBack);

            pileOfCoins.transform.GetChild(i).GetComponent<RectTransform>().DOAnchorPos(new Vector2(400f, 840f), 0.8f)
                .SetDelay(delay + 0.5f).SetEase(Ease.InBack);


            pileOfCoins.transform.GetChild(i).DORotate(Vector3.zero, 0.5f).SetDelay(delay + 0.5f)
                .SetEase(Ease.Flash);


            pileOfCoins.transform.GetChild(i).DOScale(0f, 0.3f).SetDelay(delay + 1.5f).SetEase(Ease.OutBack);

            delay += 0.1f;
        }

        Invoke("PlayCoinSound", 1);
        InvokeRepeating("GiveCoins", .1f, .1f);
    }


    private void PlayCoinSound()
    {
        AudioManager.Instance.Play("Coins");
    }

    int count = 0;
    void GiveCoins()
    {
        count++;

        if (count == 25)
            CancelInvoke("GiveCoins");

        FindObjectOfType<CoinsManager>().AddMoney(2);
    }
}
