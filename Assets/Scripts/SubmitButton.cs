using UnityEngine;
using TMPro;

public class SubmitButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI letterSubmit;
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
    }

    public void ClickSubmit()
    {
        string letter = letterSubmit.GetComponent<TMP_Text>().text.ToString();
        letter = letter.Replace("\u200B", "");
        Debug.Log(letter);
        if (letter.Length <= 0)
        {
            Debug.Log("Il n'y a rien !!!");
        }
        else if(letter.Length > 1)
        {
            Debug.Log("Il faut mettre une seul lettre à la fois !!!");
        }
        else if(gameManager.lettresUsed.Contains(letter))
        {
            Debug.Log("La lettre a déjà été encodé !!!");
        }
        else
        {
            Debug.Log("Votre lettre est prise en charge !!!");
            gameManager.lettresUsed += letter;
            foreach (char c in letter)
            {
                Debug.Log((int)c);
            }
            if (gameManager.hiddenWord.Contains(letter))
            {
                gameManager.LetterTrue();
            }
            else
            {
                if(gameManager.lettresFalse.Length == 0)
                {
                    gameManager.lettresFalse += (letter);
                }
                else
                {
                    gameManager.lettresFalse += (", " + letter);
                }
                gameManager.LetterFalse();
            }
        }
    }
}
