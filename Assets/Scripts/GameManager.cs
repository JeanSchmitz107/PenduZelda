using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textHiddenWord;
    private string hiddenWordChecked = "";
    [SerializeField] private TextMeshProUGUI textNbrTentatives;
    [SerializeField] private int tentatives = 0;
    [SerializeField] private TextMeshProUGUI textLettersFalse;
    [SerializeField] private Image imagePendu;
    [SerializeField] private Sprite[] imageInTimePendu;
    [SerializeField] public string hiddenWord = "word";
    [SerializeField] public string lettresUsed = "";
    [SerializeField] public string lettresFalse = "";


    private void Start()
    {
        tentatives = 6;
        InitializeGame();
    }

    public void InitializeGame()
    {
        hiddenWordCheck();
        textHiddenWord.GetComponent<TMP_Text>().text = hiddenWordChecked;
        textNbrTentatives.GetComponent<TMP_Text>().text = ("Tentatives restantes : " + tentatives).ToString();
        textLettersFalse.GetComponent<TMP_Text>().text = lettresFalse.ToString();
        if(tentatives >= 0)
        {
            imagePendu.sprite = imageInTimePendu [tentatives];
        }
    }

    public void LetterTrue()
    {
        InitializeGame();
    }
    public void LetterFalse()
    {
        tentatives--;
        InitializeGame();
    }

    public void hiddenWordCheck()
    {
        int nbrLetterTrue = 0;
        hiddenWordChecked = "";
        for (int i = 0; i < hiddenWord.Length; i++)
        {
            char hiddenLetters = hiddenWord[i];
            if (lettresUsed.Contains(hiddenWord[i]))
            {
                hiddenWordChecked += (hiddenWord[i]);
                nbrLetterTrue++;
            }
            else
            {
                hiddenWordChecked += ("_");
            }
        }
        
        if(nbrLetterTrue == hiddenWord.Length)
        {
            Victory();
        }

        if (tentatives <= 0)
        {
            GameOver();
        }
    }

    public void Victory()
    {
        Debug.Log("Victoir ^^");
    }

    public void GameOver()
    {
        Debug.Log("Dommage...");
    }
}
