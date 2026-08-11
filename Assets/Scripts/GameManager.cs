using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {


    public static GameManager Instance { get; private set; }


    private static int levelNumber = 1;
    private static int totalScore = 0;


    public static void ResetStaticData() {
        levelNumber = 1;
        totalScore = 0;
    }


    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnpaused;


    [SerializeField] private List<GameLevel> gameLevelList;
    [SerializeField] private CinemachineCamera cinemachineCamera;


    private int score;
    private float time;
    private bool isTimerActive;


    private void Awake() {
        Instance = this;
    }

    private void Start() {
        Lander.Instance.OnCoinPickup += Lander_OnCoinPickup;     // Lander_OnCoinPickup is the method listening to the event
        Lander.Instance.OnLanded += Lander_OnLanded;             // Lander_OnLanded is the method listening to the event // we are using Instance property because we are using singleton pattern that means we are able to do it faster because we are not doing it the slow way by using [SerializeField].
        Lander.Instance.OnStateChanged += Lander_OnStateChanged;

        GameInput.Instance.OnMenuButtonPressed += GameInput_OnMenuButtonPressed;
        LoadCurrentLevel();
    }

    private void GameInput_OnMenuButtonPressed(object sender, System.EventArgs e) {
        PauseUnpauseGame();
    }

    private void Lander_OnStateChanged(object sender, Lander.OnStateChangedEventArgs e) {
        isTimerActive = e.state == Lander.State.Normal;                 // this line means we are checking if the state is Normal then we are setting isTimerActive to true otherwise false.

        if (e.state == Lander.State.Normal) {
            cinemachineCamera.Target.TrackingTarget = Lander.Instance.transform;
            CinemachineCameraZoom2D.Instance.SetNormalOrthographicSize();
        }
    }

    private void Update() {
        if (isTimerActive) {
            time += Time.deltaTime;
        }
    }

    private void LoadCurrentLevel() {
        GameLevel gameLevel = GetGameLevel();
        GameLevel spawnedGameLevel = Instantiate(gameLevel, Vector3.zero, Quaternion.identity);
        Lander.Instance.transform.position = spawnedGameLevel.GetLanderStartPosition();
        cinemachineCamera.Target.TrackingTarget = spawnedGameLevel.GetCameraStartTargetTransform();
        CinemachineCameraZoom2D.Instance.SetTargetOrthographicSize(spawnedGameLevel.GetZoomedOutOrthographicSize());
    }

    private GameLevel GetGameLevel() {
        foreach (GameLevel gameLevel in gameLevelList) {
            if (gameLevel.GetLevelNumber() == levelNumber) {
                return gameLevel;
            }
        }
        return null;
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e) {       // the delegate's parameters are same as the stored method's parameters. // OnLandedEventArgs is the class which is sending extra data to the listener method Lander_OnLanded.  
        AddScore(e.score);
    }

    private void Lander_OnCoinPickup(object sender, System.EventArgs e) {         // it is calling another method named AddScore 
        AddScore(500);
    }

    public void AddScore(int addScoreAmount) {
        score += addScoreAmount;
        Debug.Log(score);
    }

    public int GetScore() {         // we are using this method in StatsUI.cs to get the score value.
        return score;
    }

    public float GetTime() {        // we are using this method in StatsUI.cs to get the time value
        return time;
    }

    public int GetTotalScore() {
        return totalScore;
    }

    public void GoToNextLevel() {
        levelNumber++;
        totalScore += score;

        if (GetGameLevel() == null) {
            // No more levels
            SceneLoader.LoadScene(SceneLoader.Scene.GameOverScene);
        } else {
            // We still have more levels
            SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
        }
    }

    public void RetryLevel() {
        SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
    }

    public int GetLevelNumber() {             // we are using this method in StatsUI.cs to get the level number value
        return levelNumber;
    }

    public void PauseUnpauseGame() {
        if (Time.timeScale == 1f) {
            PauseGame();
        } else {
            UnpauseGame();
        }
    }

    public void PauseGame() {
        Time.timeScale = 0f;
        OnGamePaused?.Invoke(this, EventArgs.Empty);
    }

    public void UnpauseGame() {
        Time.timeScale = 1f;
        OnGameUnpaused?.Invoke(this, EventArgs.Empty);
    }

}