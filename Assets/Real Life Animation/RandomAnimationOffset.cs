using UnityEngine;

[RequireComponent(typeof(Animator))]
public class RandomAnimationOffset : MonoBehaviour
{
    [Tooltip("Slightly randomize speed too so they don't stay in a fixed rhythm.")]
    [SerializeField] private bool randomizeSpeed = true;
    [SerializeField] private float minSpeed = 0.9f;
    [SerializeField] private float maxSpeed = 1.1f;

    private void Start()
    {
        Animator animator = GetComponent<Animator>();

        // Get the currently playing animation state on Layer 0
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        // Replay it from a random normalized time (0.0 = start, 1.0 = end)
        animator.Play(state.fullPathHash, 0, Random.Range(0f, 1f));

        if (randomizeSpeed)
        {
            animator.speed = Random.Range(minSpeed, maxSpeed);
        }
    }
}