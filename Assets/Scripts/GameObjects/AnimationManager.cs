using UnityEngine;
using System.Collections;

public class AnimationManager : MonoBehaviour
{
    public Animator _animator;
    private SpriteRenderer sprite;
    private Vector2 OGcoordinates;
    private Quaternion OGrotation;

    void Start()
    {
        _animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        sprite.enabled = false;
        OGcoordinates = transform.position;
        OGrotation = transform.rotation;
    }

    public IEnumerator AnimateAndWait(string BoolName, string AnimationName)
    {
        Debug.Log("1 - Entrou na Coroutine");

        sprite.enabled = true;

        _animator.SetBool(BoolName, true);

        Debug.Log("2 - Bool ativado");

        yield return null;

        Debug.Log("3 - Passou do primeiro yield");

        while (!_animator.GetCurrentAnimatorStateInfo(0).IsName(AnimationName))
        {
            yield return null;
        }

        Debug.Log("4 - Entrou na animação");

        while (_animator.GetCurrentAnimatorStateInfo(0).IsName(AnimationName) &&
            _animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        Debug.Log("5 - Animação terminou");

        _animator.SetBool(BoolName, false);

        Return();
    }

    private void Return()
    {
        sprite.enabled = false;
        transform.position = OGcoordinates;
        transform.rotation = OGrotation;
    }
   
}
