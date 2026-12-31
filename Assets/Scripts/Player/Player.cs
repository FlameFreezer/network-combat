using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [SerializeField] private BoxCollider2D _collider;
    private Rigidbody2D _body;
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //_body = GetComponent<Rigidbody2D>();
    }

    private void Awake()
    {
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
            //_body.linearVelocity = speed * data.moveDirection;
            var motion = speed * Runner.DeltaTime * new Vector3(data.moveDirection.x, data.moveDirection.y, 0.0f);
            List<RaycastHit2D> hits = new();
            int numHits = _collider.Raycast(motion.normalized, ContactFilter2D.noFilter, hits, motion.magnitude);
            if (numHits == 0)
            {
                transform.position += motion;
            }
            else
            {
                Debug.Log($"Hit fraction: {hits[0].fraction}");
                transform.position += hits[0].fraction * motion;
            }
        }
    }
}
