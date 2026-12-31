using Fusion;
using Fusion.Addons.Physics;
using UnityEngine;

public class Player : NetworkBehaviour
{
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void Awake()
    {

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
            var motion = speed * Runner.DeltaTime * new Vector3(data.moveDirection.x, data.moveDirection.y, 0.0f);
            transform.position += motion;
        }
    }
}
