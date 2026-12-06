using NUnit.Framework.Internal;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;
    [SerializeField] private GameObject _timeRemainingUI;

    [SerializeField] private GameObject _rareUI;
    [SerializeField] private GameObject _uncommonUI;
    [SerializeField] private GameObject _commonUI;

    [SerializeField] private GameObject _finalRareScore;
    [SerializeField] private GameObject _finalUncommonScore;
    [SerializeField] private GameObject _finalCommonScore;
    [SerializeField] private GameObject _finalScore;

    [SerializeField] private AudioSource _backgroundMusic;

    [SerializeField] private NPC[] geckos;


    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    private float _timeRemaining;
    private bool _runGame;

    private TextMeshProUGUI _timeTextUI;
    private TextMeshProUGUI _rareTextUI;
    private TextMeshProUGUI _uncommonTextUI;
    private TextMeshProUGUI _commonTextUI;

    private TextMeshProUGUI _finalRareTextUI;
    private TextMeshProUGUI _finalUncommonTextUI;
    private TextMeshProUGUI _finalCommonTextUI;
    private TextMeshProUGUI _finalTotalUI;

    private void Start()
    {
        _backgroundMusic.Play();

        SetGameEnabled(false);

        _rareTextUI = _rareUI.GetComponent<TextMeshProUGUI>();
        _uncommonTextUI = _uncommonUI.GetComponent<TextMeshProUGUI>();
        _commonTextUI = _commonUI.GetComponent<TextMeshProUGUI>();

        UpdatePointsText();
        _timeTextUI = _timeRemainingUI.GetComponent<TextMeshProUGUI>();
        _timeTextUI.text = _maxTimeSeconds.ToString("F2");

        _finalRareTextUI = _finalRareScore.GetComponent<TextMeshProUGUI>();
        _finalUncommonTextUI = _finalUncommonScore.GetComponent<TextMeshProUGUI>();
        _finalCommonTextUI = _finalCommonScore.GetComponent<TextMeshProUGUI>();
        _finalTotalUI = _finalScore.GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;

            _timeTextUI.text = _timeRemaining.ToString("F2");

            if (_timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        
        SetGameEnabled(true);

        _timeRemaining = _maxTimeSeconds;

        _rarePoints = 0;
        _uncommonPoints = 0;
        _commonPoints = 0;

        foreach (NPC g in geckos)
        {
            g.startRunning();
        }

    }

    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    private void EndGame()
    {
        SetGameEnabled(false);
        _gameOverUI.SetActive(true);

        _finalRareTextUI.text = _rarePoints.ToString() + " rare";
        _finalUncommonTextUI.text = _uncommonPoints.ToString() + " uncommon";
        _finalCommonTextUI.text = _commonPoints.ToString() + " common";

        int total = (_rarePoints * 3) + (_uncommonPoints * 2) + (_commonPoints);

        _finalTotalUI.text = "Final Score: " + total.ToString();
    }

    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _runGame = enabled;

    }

    public void CollectItem (Rarity rarity)
    {
        switch(rarity)
        {
            case Rarity.Rare:
                _rarePoints++;
                break;

            case Rarity.Uncommon:
                _uncommonPoints++;
                break;

            case Rarity.Common:
                _commonPoints++;
                break;

        }

        UpdatePointsText();
    }

    public void RemoveItem (Rarity rarity)
    {

        Debug.Log("Removed " + rarity);

        switch (rarity)
        {
            case Rarity.Rare:
                _rarePoints--;
                break;

            case Rarity.Uncommon:
                _uncommonPoints--;
                break;

            case Rarity.Common:
                _commonPoints--;
                break;

        }

        UpdatePointsText();
    }

    private void UpdatePointsText()
    {
        _rareTextUI.text = "Rare: " + _rarePoints.ToString();
        _uncommonTextUI.text = "Uncommon: " + _uncommonPoints.ToString();
        _commonTextUI.text = "Common: " + _commonPoints.ToString();
    }
}