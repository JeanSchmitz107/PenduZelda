using JetBrains.Annotations;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textNbrTentatives;
    [SerializeField] private int tentatives = 0;
    [SerializeField] private TextMeshProUGUI textLettersFalse;
    [SerializeField] private Texture imagePendu;

    private void Start()
    {
        InitializeGame();
    }

    public void InitializeGame()
    {
        tentatives = 6;
        textNbrTentatives.GetComponent<TMP_Text>().text = ("Tentatives restantes : " + tentatives).ToString();
        textLettersFalse.GetComponent<TMP_Text>().text = "".ToString();
        imagePendu.GetComponent<Texture>();

    }
}
