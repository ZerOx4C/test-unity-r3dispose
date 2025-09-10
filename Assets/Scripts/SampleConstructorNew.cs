using R3;
using UnityEngine;

public class SampleConstructorNew : MonoBehaviour
{
    private readonly Subject<Unit> _onEvent = new();

    public Observable<Unit> OnEvent => _onEvent;
}
