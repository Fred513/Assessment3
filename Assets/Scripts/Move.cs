using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PacStudentMovement : MonoBehaviour
{
    public float moveSpeed = 2f; 
    public Transform[] pathPoints; 
    public Animator animator;   
    public AudioSource moveAudio; 

    private int currentIndex = 0;
    private Vector3 targetPos;

    void Start()
    {
        if (pathPoints.Length == 0)
        {
            Debug.LogError("!");
            return;
        }

        targetPos = pathPoints[0].position;

        if (moveAudio != null)
            moveAudio.Play();
    }

    void Update()
    {
        MoveAlongPath();
    }

    void MoveAlongPath()
    {
        if (pathPoints.Length == 0) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            currentIndex = (currentIndex + 1) % pathPoints.Length;
            targetPos = pathPoints[currentIndex].position;
            UpdateAnimatorDirection();
        }
    }

    void UpdateAnimatorDirection()
    {
        if (animator == null) return;

        Vector3 dir = (targetPos - transform.position).normalized;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0) animator.Play("Right");
            else animator.Play("Left");
        }
        else
        {
            if (dir.y > 0) animator.Play("Up");
            else animator.Play("Down");
        }
    }
}
