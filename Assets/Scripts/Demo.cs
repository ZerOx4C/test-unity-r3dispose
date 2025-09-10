using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using R3;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Demo : MonoBehaviour
{
    [Serializable]
    public class Entry
    {
        private readonly Action _action;

        public string title;
        public bool perform;

        public Entry(string title, Action action)
        {
            this.title = title;
            _action = action;
        }

        public void Update()
        {
            if (!perform)
            {
                return;
            }

            perform = false;
            _action?.Invoke();
        }
    }

    [CustomPropertyDrawer(typeof(Entry))]
    private class EntryEditor : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var titleProperty = property.FindPropertyRelative(nameof(Entry.title));
            var performProperty = property.FindPropertyRelative(nameof(Entry.perform));
            performProperty.boolValue = EditorGUI.Toggle(new Rect(position.x, position.y, 25, position.height), performProperty.boolValue);
            EditorGUI.LabelField(new Rect(position.x + 25, position.y, position.width - 25, position.height), titleProperty.stringValue);
            property.serializedObject.ApplyModifiedProperties();
        }
    }

    public SampleAddToThis sampleAddToThisPrefab;
    public SampleConstructorNew sampleConstructorNewPrefab;
    public SampleUnityEvent sampleUnityEventPrefab;
    public List<Entry> testList = new();
    public bool destroy;
    public bool transition;

    private void Awake()
    {
        AddTest(sampleAddToThisPrefab, true, false);
        AddTest(sampleConstructorNewPrefab, true, false);
        AddTest(sampleUnityEventPrefab, true, false);
        AddTest(sampleAddToThisPrefab, false, false);
        AddTest(sampleConstructorNewPrefab, false, false);
        AddTest(sampleUnityEventPrefab, false, false);
        AddTest(sampleAddToThisPrefab, false, true);
        AddTest(sampleConstructorNewPrefab, false, true);
        AddTest(sampleUnityEventPrefab, false, true);
    }

    private void Update()
    {
        foreach (var entry in testList)
        {
            entry.Update();
        }

        if (transition)
        {
            transition = false;
            SceneManager.LoadScene("Scenes/SubScene");
        }
    }

    private void AddTest<T>(T prefab, bool preActive, bool postActive) where T : MonoBehaviour
    {
        testList.Add(new Entry($"{prefab.name}, {preActive}, {postActive}", () =>
        {
            var instance = Instantiate2(prefab, preActive, postActive);
            DestroyWithFlagAsync(instance).Forget();
        }));
    }

    private T Instantiate2<T>(T prefab, bool preActive, bool postActive) where T : MonoBehaviour
    {
        Debug.Log($"begin: {prefab.name}, {preActive}, {postActive}");
        prefab.gameObject.SetActive(preActive);
        var instance = Instantiate(prefab);
        prefab.gameObject.SetActive(true);

        switch (instance)
        {
            case SampleAddToThis o:
            {
                o.OnEvent.Subscribe(_ => { }).AddTo(this);
                break;
            }
            case SampleConstructorNew o:
            {
                o.OnEvent.Subscribe(_ => { }).AddTo(this);
                break;
            }
            case SampleUnityEvent o:
            {
                o.OnEvent.AsObservable(instance.destroyCancellationToken).Subscribe(_ => { }).AddTo(this);
                break;
            }
        }

        if (postActive)
        {
            prefab.gameObject.SetActive(true);
        }

        return instance;
    }

    private async UniTask DestroyWithFlagAsync(MonoBehaviour instance)
    {
        await UniTask.WaitUntil(() => destroy);
        destroy = false;
        Destroy(instance.gameObject);
        Debug.Log("destroyed");
    }
}
