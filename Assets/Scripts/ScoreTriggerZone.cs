using System;
using UnityEngine;

public class ScoreTriggerZone : MonoBehaviour
{
    public static event Action PointScored;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //PlayerController player = collision.TryGetComponent<PlayerController>(out var _player);

        if (collision.TryGetComponent<PlayerController>(out var player))
        {
            Debug.Log("+1 point");
            PointScored?.Invoke();
        }
    }
}