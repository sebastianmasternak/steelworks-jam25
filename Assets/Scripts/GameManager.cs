using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameManager : SingletonBehaviour<GameManager>
{
        private int _currentScene;
        public event Action OnPlayerDied;
        [SerializeField] private GameObject gameOverCanvas;

        protected override void Awake()
        {
                base.Awake();
                if (instance == this)
                {
                        DontDestroyOnLoad(gameObject);
                }
        }

        public void RestartLevel()
        {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                Debug.Log(gameObject.name + " has been restarted");
        }

        public void NextLevel()
        { 
                Time.timeScale = 1f;
                int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
                if (nextIndex < SceneManager.sceneCountInBuildSettings)
                {
                        PlayerPrefs.SetInt("CurrentLevel", nextIndex);
                        SceneManager.LoadScene(nextIndex);
                }
                else
                {
                        SceneManager.LoadScene(0); //TODO Game is Win, must be changed 
                }
        }

        private void OnEnable()
        {
                EnemyChaser.OnPlayerCaught += PlayerDied;
        }

        private void OnDisable()
        {
                EnemyChaser.OnPlayerCaught -= PlayerDied;
        }

        private void PlayerDied()
        {
                Time.timeScale = 0f;
                Debug.Log(gameObject.name + " has been caught by the enemy");
                gameOverCanvas.SetActive(true);
        }
}