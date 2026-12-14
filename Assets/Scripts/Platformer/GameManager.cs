using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //private int coins;
    //private int gems;
    //private int keys;
    [SerializeField] TextMeshProUGUI coinText;
    [SerializeField] TextMeshProUGUI gemText;
    [SerializeField] TextMeshProUGUI keyText;
    public int Gems { get; set; }
    public int Coins { get; set; }
    public int Keys { get; set; }

    public static GameManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddCoins()
    {
        Coins++;
        coinText.text = Coins.ToString();
    }
    public void AddGems()
    {
        Gems++;
        gemText.text = Gems.ToString();
    }
    public void AddKeys()
    {
        Keys++;
        keyText.text = Keys.ToString();
    }
}
