using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    int punt;
    [SerializeField] TMP_Text puntText;

    private void Awake()
    {
        GameManager.instance = this;
    }

    public void AddPoints(int points)
    {
        punt += points;
        puntText.text = punt.ToString();
    }
}
