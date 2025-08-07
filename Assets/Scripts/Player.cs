using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Animator animator;
    public bool isDead;
    public AudioSource audioSource;
    public AudioClip clip;
    public CapsuleCollider capsuleCollider;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "rock")
        {
            //  capsuleCollider.direction = 2;
            animator.SetTrigger("death");
            isDead = true;
            audioSource.PlayOneShot(clip);
        }
    }
}
