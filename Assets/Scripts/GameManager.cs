using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    //reference game objects
    public GameObject scoreBoard;
    public GameObject menuPanel;
    public GameObject creditsPanel;
    public GameObject player;
    public GameObject enemySpawner;
    public GameObject GameOver; //reference to game over UI element
    public GameObject scoreUIText;
    public GameObject GameOverBGM;
    public GameObject MainBGM;

    public enum GameState
    {
        Opening,
        Credits,
        Gameplay,
        GameOver
    }
    GameState GMState;

    void Start()
    {
        GMState = GameState.Opening;
        UpdateGameState();
    } 

    // Update game state
    void UpdateGameState()
    {
        switch (GMState)
        {
            case GameState.Opening:
                MainBGM.SetActive(true); 
                StartCoroutine(FadeOut(GameOverBGM.GetComponent<AudioSource>(), 1f));
                StartCoroutine(FadeIn(MainBGM.GetComponent<AudioSource>(), 1f));
                GameOver.SetActive(false); //hide game over
                creditsPanel.SetActive(false); //hide credits panel
                menuPanel.SetActive(true); //show menu panel
                // player.SetActive(true); //show player
                break;
            
            case GameState.Credits:
                menuPanel.SetActive(false); //hide menu panel 
                creditsPanel.SetActive(true); //show credits panel
                break;

            case GameState.Gameplay:
                MainBGM.SetActive(true); //play main music
                scoreUIText.GetComponent<GameScore>().Score = 0; //reset score
                menuPanel.SetActive(false); //hide menu panel
                player.SetActive(true); //show player
                player.GetComponent<Health>().resetHealth(); //reset player health
                player.GetComponent<PlayerController>().Init(); //initialize player
                enemySpawner.GetComponent<EnemySpawner>().StartSpawning(); //start enemy spawner
                break;

            case GameState.GameOver:
                enemySpawner.GetComponent<EnemySpawner>().StopSpawning(); //stop enemy spawner
                MainBGM.GetComponent<AudioSource>().Stop(); //stop main music
                GameOverBGM.SetActive(true); //play game over music
                GameOverBGM.GetComponent<AudioSource>().Play();
                GameOver.SetActive(true); //display game over
                Invoke("ShowOpening", 5f); //reset game to opening
                break;

        }
    }

    //set game manager state
    public void SetGameState(GameState state)
    {
        GMState = state;
        UpdateGameState();
    }

    public void StartGame()
    {
        GMState = GameState.Gameplay;
        UpdateGameState();
    }

    public void ShowOpening()
    {
        GMState = GameState.Opening;
        UpdateGameState();
    }

    public void ShowCredits()
    {
        GMState = GameState.Credits;
        UpdateGameState();
    }

    //Music fade in and out 
    IEnumerator FadeOut(AudioSource audioSource, float duration)
    {
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / duration;
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume;
    }

    IEnumerator FadeIn(AudioSource audioSource, float duration)
    {
        audioSource.volume = 0;
        audioSource.Play();

        while (audioSource.volume < 1)
        {
            audioSource.volume += Time.deltaTime / duration;
            yield return null;
        }

        audioSource.volume = 1;
    }
}
