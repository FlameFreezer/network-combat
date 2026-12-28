using NetCombat.Core;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class SessionNameLabel : MonoBehaviour
{
    private TextMeshProUGUI _tmp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _tmp = GetComponent<TextMeshProUGUI>(); 
        EventBus.Instance.OnSessionJoined += (sessionName) =>
        {
            _tmp.text = $"Session Name: {sessionName}";
        };
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
