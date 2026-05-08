using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState { patrol, Chase }

    [Header("Referensi")]
    public Transform player;

    [Header("Speed Setting")]
    public float patrolspeed = 2f;
    public float chasespeed = 4f;

    [Header("Detection")]
    public float chaserange = 6f;
    public float patrolchange = 6f;

    private Rigidbody2D rb;
    private Vector2 move;
    private float patroltime;
    private EnemyState currenstate;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currenstate = EnemyState.patrol;
        ChooseRandom();
    }

    private void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        switch (currenstate)
        {
            case EnemyState.patrol:
                Patrol(distance);
                break;

            case EnemyState.Chase:
                Chase(distance);
                break;
        }
        RotateMovement();
    }

    private void FixedUpdate()
    {
        float speed = currenstate == EnemyState.patrol ? patrolspeed : chasespeed;
        rb.linearVelocity = move * speed;
    }
    private void ChooseRandom()
    {
        //mulai dari angka awal dan selesai belum angka akhir
        float x = UnityEngine.Random.Range(-1, 1);
        float y = UnityEngine.Random.Range(-1, 1);

        move = new Vector2(x, y).normalized;
    }

    void Patrol(float jarak)
    {
        patroltime += Time.deltaTime;

        if (patroltime >= patrolchange)
        {
            ChooseRandom();
            patroltime = 0;
        }
        if (jarak <= chaserange)
        {
            currenstate = EnemyState.Chase;
        }
    }

    void Chase(float jarak)
    {
        move = (player.position - transform.position).normalized;

        if (jarak >= chaserange)
        {
            currenstate = EnemyState.patrol;
            ChooseRandom();
        }
    }

    void RotateMovement()
    {
        if (move != Vector2.zero)
        {
            float angel = Mathf.Atan2(move.y, move.x) * Mathf.Rad2Deg;
            angel += 90;

            //quaternion ->
            Quaternion target = Quaternion.Euler(0, 0, angel);

            transform.rotation = Quaternion.RotateTowards
                (
                transform.rotation,
                target,
                250f * Time.deltaTime
                );
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (currenstate == EnemyState.patrol)
        {
            ChooseRandom();
        }
    }

}