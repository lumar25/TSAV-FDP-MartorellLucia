using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private int manzanitaAmount = 0;

    [SerializeField] private TextMeshProUGUI manzanitaText;

    private void Start()
    {
        UpdateUI();
    }

    public void AddManzanita()
    {
        manzanitaAmount++;
        UpdateUI();
    }

    public void CleanManzanitas()
    {
        manzanitaAmount = 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        manzanitaText.text = manzanitaAmount.ToString();
    }
}