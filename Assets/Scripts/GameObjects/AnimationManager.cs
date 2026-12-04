
using UnityEngine;
using System.Collections;

public class AnimationManager : MonoBehaviour
{
    public Animator _animator;
    private SpriteRenderer sprite;
    private Vector3 OGcoordinates;
    private Quaternion OGrotation;

    private bool isAnimating;

    void Awake()
    {
        if (_animator == null)
            _animator = GetComponent<Animator>();

        sprite = GetComponent<SpriteRenderer>();

        OGcoordinates = transform.position;
        OGrotation = transform.rotation;

        if (sprite != null)
            sprite.enabled = false;
    }

    public void PlayAnimation(string BoolName, string AnimationName)
    {
        if (!isAnimating)
            StartCoroutine(AnimateAndWait(BoolName, AnimationName));
    }

    public IEnumerator AnimateAndWait(string BoolName, string AnimationName)
    {
        if (_animator == null || sprite == null)
        {
            Debug.LogError($"Componentes faltando em {gameObject.name}");
            yield break;
        }

        isAnimating = true;
        sprite.enabled = true;

        _animator.SetBool(BoolName, true);

        float timeout = 5f;
        float timer = 0f;

        yield return null;

        while (!_animator.GetCurrentAnimatorStateInfo(0).IsName(AnimationName))
        {
            timer += Time.deltaTime;

            if (timer >= timeout)
            {
                Debug.LogWarning($"Estado {AnimationName} não foi encontrado em {gameObject.name}");
                break;
            }

            yield return null;
        }

        timer = 0f;

        while (_animator.GetCurrentAnimatorStateInfo(0).IsName(AnimationName) &&
               _animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            timer += Time.deltaTime;

            if (timer >= timeout)
                break;

            yield return null;
        }

        _animator.SetBool(BoolName, false);

        Return();

        isAnimating = false;
    }

    private void Return()
    {
        if (sprite != null)
            sprite.enabled = false;

        transform.position = OGcoordinates;
        transform.rotation = OGrotation;
    }
}
