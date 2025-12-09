using UnityEngine;

public class PlayerFireInteraction : MonoBehaviour
{
    public Animator animator;
    public KeyCode interactKey = KeyCode.E;

    private bool isNearFire = false;
    private bool isSittingByFire = false;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!isNearFire) return;

        if (!isSittingByFire && Input.GetKeyDown(interactKey))
        {
            SitDownToFire();
        }
        else if (isSittingByFire && Input.GetKeyDown(interactKey))
        {
            WalkAwayFromFire();
        }
    }

    void SitDownToFire()
    {
        isSittingByFire = true;
        animator.SetBool("IsSittingByFire", true);
        animator.SetTrigger("SitDownToFire");
    }

    void WalkAwayFromFire()
    {
        isSittingByFire = false;
        animator.SetBool("IsSittingByFire", false);
        animator.SetTrigger("WalkAwayFromFire");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fire"))
        {
            isNearFire = true;
            animator.SetBool("IsNearFire", true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Fire"))
        {
            isNearFire = false;
            animator.SetBool("IsNearFire", false);
        }
    }
}