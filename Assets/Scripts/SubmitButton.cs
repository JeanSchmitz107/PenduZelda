using UnityEngine;
using TMPro;
using System;
using UnityEngine.UIElements;

public class SubmitButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI letterSubmit;

    private void Start()
    {
    }

    public void ClickSubmit()
    {
        string letter = letterSubmit.GetComponent<TMP_Text>().text.ToString();
        Debug.Log(letter);
        if (letter.Length < 2)
        {
            Debug.Log("Il n'y a rien !!!");
        }
        else if(letter.Length > 2)
        {
            Debug.Log("Il faut mettre une seul lettre à la fois !!!");
        }
        else
        {
            Debug.Log("Votre lettre est prise en charge !!!");
        }
    }
}
