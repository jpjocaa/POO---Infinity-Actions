
using UnityEngine;
using System.Collections;

public class PlayerAnimations : MonoBehaviour
{
    public Animator playerAnimator;

    void Awake()
    {
        if (playerAnimator == null)
            playerAnimator = GetComponent<Animator>();
    }

    public IEnumerator AnimationRoutine(string DirectionText, string StateName)
    {
        if (playerAnimator == null)
        {
            Debug.LogError("Animator do jogador não encontrado.");
            yield break;
        }

        playerAnimator.SetBool(DirectionText, true);

        float timeout = 5f;
        float timer = 0f;

        yield return null;

        while (!playerAnimator.GetCurrentAnimatorStateInfo(0).IsName(StateName))
        {
            timer += Time.deltaTime;

            if (timer >= timeout)
            {
                Debug.LogWarning("Estado do jogador não encontrado: " + StateName);
                playerAnimator.SetBool(DirectionText, false);
                yield break;
            }

            yield return null;
        }

        timer = 0f;

        while (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName(StateName) &&
               playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            timer += Time.deltaTime;

            if (timer >= timeout)
                break;

            yield return null;
        }

        playerAnimator.SetBool(DirectionText, false);
    }
}
