
using UnityEngine;
using System.Collections;

public class EventsOptions
{
    private int LIMITE_DE_FALHA = 30;

    public void Prosseguir(GameManager manager)
    {
        manager.Caminhada();
    }

    public bool CalcularSucesso(int limite, int bonus = 0)
    {
        if (limite <= 0)
            return false;

        int taxaDeSucesso = Random.Range(0, limite) + bonus;

        Debug.Log($"Taxa de sucesso sorteada: {taxaDeSucesso}");

        return taxaDeSucesso >= LIMITE_DE_FALHA;
    }

    public void ResolverAcao(GameManager manager,int limite,int bonus,string msgSucesso,string msgFalha,string Bool,string Animation,AnimationManager Animator)
    {
        manager.StartCoroutine(ResolverAcaoRoutine(manager,limite,bonus,msgSucesso,msgFalha,Bool,Animation,Animator));
        Debug.Log("Worked");
    }

    private IEnumerator ResolverAcaoRoutine(GameManager manager,int limite,int bonus,string msgSucesso,string msgFalha,string Bool,string Animation,AnimationManager Animator)
    {
        bool sucesso = CalcularSucesso(limite, bonus);

        if (sucesso)
        {
            if (Animator != null)
            {
                yield return Animator.AnimateAndWait("Conseguiu", "Sucess");
                yield return manager.playerAnimations.AnimationRoutine("Conseguiu", "Sucess");

            }
                

            manager.MostrarResultado(msgSucesso);
        }
        else
        {
            Coroutine animacaoObjeto = null;
            Coroutine animacaoPlayer = null;

            if (Animator != null)
            {
                animacaoObjeto = Animator.StartCoroutine(
                    Animator.AnimateAndWait(Bool, Animation)
                );
            }

            if (manager.playerAnimations != null)
            {
                animacaoPlayer = manager.playerAnimations.StartCoroutine(
                    manager.playerAnimations.AnimationRoutine("Died", "DIE")
                );
            }

            if (animacaoObjeto != null)
                yield return animacaoObjeto;

            if (animacaoPlayer != null)
                yield return animacaoPlayer;

            manager.FimDeJogo(msgFalha);
        }
    }
}

