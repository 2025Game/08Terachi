using UnityEngine;

public class Ball : MonoBehaviour
{
    // ‰½‚©‚ª‚Ô‚Â‚©‚Á‚½uŠÔ‚É©•ªiRobberj‚ğÁ‚·
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}