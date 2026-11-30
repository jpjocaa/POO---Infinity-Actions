using UnityEngine;
using System.Collections;


public class PlayerAnimations : MonoBehaviour
{
    public Animator playerAnimator;


    void Start()
    {
        playerAnimator = GetComponent<Animator>();
        
    }


    public IEnumerator AnimationRoutine(string DirectionText, string StateName)
    {

        Debug.Log("Coroutine começou");

        playerAnimator.SetBool(DirectionText, true);

        yield return null;

        Debug.Log("Bool ativado: " + DirectionText  );



        while (!playerAnimator.GetCurrentAnimatorStateInfo(0).IsName(StateName)) //Peguei a logica de um codigo de DJW passado que eu fiz, do 2 bimestre.
        {
            yield return null;
        }

        while (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName(StateName) &&
               playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }
       playerAnimator.SetBool($"{DirectionText}", false);
       Debug.Log("Deu certo");
    }
}
