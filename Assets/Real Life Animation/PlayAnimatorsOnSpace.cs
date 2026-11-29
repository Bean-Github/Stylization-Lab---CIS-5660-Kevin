using UnityEngine;

public class PlayAnimatorsOnSpace : MonoBehaviour
{
    [SerializeField] private Animator[] animators;
    [SerializeField] private string stateName = "Start";
    [SerializeField] private bool playOnlyOnce = false;

    private bool hasPlayed = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {

            if (playOnlyOnce && hasPlayed) return;

            foreach (Animator anim in animators)
            {
                if (anim != null)
                {
                    anim.Play(stateName, 0, 0f);
                }
            }

            hasPlayed = true;
        }
    }
}