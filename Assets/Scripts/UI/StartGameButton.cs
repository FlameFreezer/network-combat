using Fusion;
using NetCombat.Core;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class StartGameButton : MonoBehaviour
{
    private Button _button;
    [SerializeField] private bool _isHost;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _button = GetComponent<Button>(); 
        _button.onClick.AddListener(() =>
        {
            if (_isHost)
            {
                EventBus.Instance.RequestStartGame(GameMode.Host);
            }
            else
            {
                EventBus.Instance.RequestStartGame(GameMode.Client);
            }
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
