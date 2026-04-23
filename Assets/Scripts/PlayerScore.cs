using TMPro;
using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    [SerializeField] private int _playerScore;
    [SerializeField] private TMP_Text _scoreText;

    void Start()
    {
        ScoreTriggerZone.PointScored += IncrementScore;
    }

    private void IncrementScore()
    {
        _playerScore++;
        _scoreText.text = $"Score: {_playerScore}";
    }
}
