using NetCombat.Core;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_InputField))]
public class SessionPasswordInput : MonoBehaviour
{
    private TMP_InputField _inputField;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _inputField = GetComponent<TMP_InputField>(); 
        _inputField.onEndEdit.AddListener((inputtedString) =>
        {
            EventBus.Instance.SessionPasswordInputted(inputtedString);
        });
        EventBus.Instance.OnSessionJoined += Deactivate;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnDestroy()
    {
        EventBus.Instance.OnSessionJoined -= Deactivate;
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }

}
