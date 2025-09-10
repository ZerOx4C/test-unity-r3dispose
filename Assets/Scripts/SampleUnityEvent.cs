using UnityEngine;
using UnityEngine.Events;

public class SampleUnityEvent : MonoBehaviour
{
    public UnityEvent OnEvent { get; } = new();
}
