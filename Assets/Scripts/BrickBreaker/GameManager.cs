using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BrickBreaker
{
    public class GameManager : MonoBehaviour
    {
        public int score;
        public int brickCount;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private GameObject LevelCompletePanel;
        [SerializeField] private TextMeshProUGUI gameOvertext;
        
        public int roundCheckScore;
        public bool gameOver;
        public static GameManager Instance;
        public Action Reset;
        private void Awake()
        {
            if(Instance == null)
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
        public bool CheckLevelCondition()
        {
            if (brickCount <= 0)
            {
                //p1 won
                Debug.Log("level won");
                gameOver = true;
                gameOvertext.text = "Level Complete";
                Reset.Invoke();
                LevelCompletePanel.SetActive(true);
            }
           
            return gameOver;

        }
        public void LoadNextScene()
        {
            int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;
            currentBuildIndex++;
            LoadScene(currentBuildIndex);
            RestartGame();
        }
        public void RestartLevel()
        {
            int currentBuildIndex = SceneManager.GetActiveScene().buildIndex;
            LoadScene(currentBuildIndex);
            RestartGame();
        }
        public void LoadScene(int index)
        {
            SceneManager.LoadScene(index);
        }
        public void AddPoint()
        {
            score++;
            scoreText.text = score.ToString();
        }
       
       
        public void RestartGame()
        {
            gameOver = false;
            LevelCompletePanel.SetActive(false);
        }
    }
}

