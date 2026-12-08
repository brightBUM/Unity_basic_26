using TMPro;
using UnityEngine;

namespace Pong
{
    public class GameManager : MonoBehaviour
    {
        public int p1Score;
        public int p2Score;
        [SerializeField] private TextMeshProUGUI p1Text;
        [SerializeField] private TextMeshProUGUI p2Text;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI gameOvertext;
        public int roundCheckScore;
        bool gameOver;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        }

        // Update is called once per frame
        void Update()
        {


        }
        public bool CheckWinCondition()
        {
            if (p1Score >= roundCheckScore)
            {
                //p1 won
                Debug.Log("p1 won");
                gameOver = true;
                gameOvertext.text = "p1 won";
                gameOverPanel.SetActive(true);
            }
            if (p2Score >= roundCheckScore)
            {
                //p2 won
                Debug.Log("p2 won");
                gameOver = true;
                gameOvertext.text = "p2 won";
                gameOverPanel.SetActive(true);
            }
            return gameOver;

        }
        public void AddP1Point()
        {
            p1Score++;
            p1Text.text = p1Score.ToString();
        }
        public void AddP2Point()
        {
            p2Score++;
            p2Text.text = p2Score.ToString();
        }
        public void ResetGame()
        {
            p1Score = 0;
            p2Score = 0;
            p1Text.text = p1Score.ToString();
            p2Text.text = p2Score.ToString();

            gameOver = false;
            gameOverPanel.SetActive(false);
        }
    }
}

