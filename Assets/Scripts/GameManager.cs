using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textNbrTentatives;
    [SerializeField] private int tentatives = 0;
    [SerializeField] private TextMeshProUGUI textLettersFalse;
    [SerializeField] private Image imagePendu;
    [SerializeField] private Sprite imageInitialPendu;
    [SerializeField] private string hiddenWord = "word";
    [SerializeField] private string lettresUsed = "wod";


    private void Start()
    {
        InitializeGame();
    }

    public void InitializeGame()
    {
        for(int i = 0; i < hiddenWord.Length; i++)
        {
            char hiddenLetters = hiddenWord[i];
            if(lettresUsed.Contains(hiddenWord[i]))
            {
                Debug.Log(hiddenWord[i]);
            }
            else if (i == hiddenWord.Length)
            {
                Debug.Log("_");
            }
            else
            {
                Debug.Log("_ ");
            }
        }


        tentatives = 6;
        textNbrTentatives.GetComponent<TMP_Text>().text = ("Tentatives restantes : " + tentatives).ToString();
        textLettersFalse.GetComponent<TMP_Text>().text = "".ToString();
        imagePendu.sprite = imageInitialPendu;
    }
}
