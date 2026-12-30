using Fusion;
using Fusion.Addons.Physics;
using UnityEngine;

public class Player : NetworkBehaviour
{
    public float speed;
    private NetworkRigidbody _netbody;
    private Rigidbody2D _body;
    [SerializeField] private SpriteRenderer _sprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void Awake()
    {
        _netbody = GetComponent<NetworkRigidbody>();
        _body = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public override void FixedUpdateNetwork()
    {
        if (GetInput(out PlayerInputData data))
        {
            data.moveDirection.Normalize();
            _body.linearVelocity = speed * data.moveDirection;
            //_body.MovePosition(speed * Runner.DeltaTime * data.moveDirection + _body.position);
            _sprite.color = Color.purple;
        }
        else
        {
            _sprite.color = Color.white;
        }
    }

}
