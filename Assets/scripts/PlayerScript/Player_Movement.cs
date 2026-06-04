using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    
    public Rigidbody2D rb;
    public Animator anim;
    public Player_Combat Player_Combat;
    


    private int FacingDirection = 1; // 1 for right, -1 for left
    private bool isKnockBack;
    private bool isAttacking;




    private void Update()
    {
        if(Input.GetButtonDown("Slash"))
        {
            Player_Combat.Slash();
        }
        
        
    }

    // FixedUpdate is called once per fixed frame
    void FixedUpdate()
    {   
        if(isKnockBack==false&&isAttacking==false){
            float Horizontal = Input.GetAxis("Horizontal");
            float Vertical = Input.GetAxis("Vertical");

            anim.SetFloat("Horizontal", Mathf.Abs(Horizontal));
            anim.SetFloat("Vertical", Mathf.Abs(Vertical));
            if(Horizontal>0&&transform.localScale.x<0||
                Horizontal < 0 && transform.localScale.x > 0)
            {
            Flip();
            }
        
        rb.velocity = new Vector2(Horizontal,Vertical)*StatsManager.instance.speed;
        }
    }

    void Flip()
        {
            FacingDirection *=-1;
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
        }

    public void KnockBack(Transform enemy, float knockBackForce,float stunTime)
    {
        isKnockBack = true;
        float YOffset = 1f; 
        Vector2 direction = (transform.position - (enemy.position + new Vector3(0,YOffset))).normalized; 
        rb.velocity = direction * knockBackForce;
        StartCoroutine(AttackCoroutine(stunTime));
    }

    IEnumerator AttackCoroutine(float stunTime)
    {
        yield return new WaitForSeconds(stunTime);
        rb.velocity = Vector2.zero;
        isKnockBack = false;
    }

    public void Attacking()
    {
        isAttacking = true;
        rb.velocity = Vector2.zero;
    }

    public void FinishAttacking()
    {
        isAttacking = false;
        
    }


}
