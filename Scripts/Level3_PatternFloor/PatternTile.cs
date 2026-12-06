using System;
using UnityEngine;

public class PatternTile : MonoBehaviour
{
    private const string TrueTag = "TruePlatform";

    public bool IsCorrect => tag == TrueTag;
    public event Action<PatternTile> OnStepped;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) OnStepped?.Invoke(this);
    }
}
