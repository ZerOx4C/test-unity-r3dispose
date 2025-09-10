using R3;
using UnityEngine;

public class SampleAddToThis : MonoBehaviour
{
    private Subject<Unit> _onEvent;

    public Observable<Unit> OnEvent => _onEvent;

    private void Awake()
    {
        _onEvent = new Subject<Unit>();
        _onEvent.AddTo(this);
    }
}
