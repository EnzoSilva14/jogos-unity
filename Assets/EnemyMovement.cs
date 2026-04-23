using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;

    private Transform _player;
    private Rigidbody2D _rb;

    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
        _rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (GameController.gameOver) return;

        Vector2 direcao = ((Vector2)_player.position - _rb.position).normalized;
        _rb.MovePosition(_rb.position + direcao * speed * Time.fixedDeltaTime);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
            GameController.TakeDamage();
    }
}
