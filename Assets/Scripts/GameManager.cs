using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; set; } //patron singeton
    public TMP_Text collectiblesText;
    public TMP_Text collectiblesTextTotal;
    public int collectiblesNumberTotal = 0;
    private int collectiblesNumber = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        collectiblesNumberTotal = transform.childCount;
        collectiblesTextTotal.text = collectiblesNumberTotal.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.childCount <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void AddCollectibles()
    {
        collectiblesNumber++;
        collectiblesText.text = collectiblesNumber.ToString();
    }
}
