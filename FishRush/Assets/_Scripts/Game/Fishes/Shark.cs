using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Shark : MonoSingleton<Shark>
{
    private int hp = 5;

    private void Start()
    {
        GameC.Instance.OnLevelEnd += End;
    }

    private void End(bool qwe)
    {
        StopAllCoroutines();
    }

    public void StartAttack()
    {
        var startPos = transform.position;
        var attackPos = transform.position + transform.forward * 2;

        IEnumerator AttackCor()
        {
            for (float t = 0; t < 1; t += Time.deltaTime / 0.15f)
            {
                transform.position = Vector3.Lerp(startPos, attackPos, t);
                yield return null;
            }
            Fish.Instance.GetDamage();
            for (float t = 0; t < 1; t += Time.deltaTime / 0.05f)
            {
                transform.position = Vector3.Lerp(attackPos, startPos, t);
                yield return null;
            }

            transform.position = startPos;

            yield return new WaitForSeconds(1.5f);
            StartCoroutine(AttackCor());
        }

        StartCoroutine(AttackCor());
    }

    public void GetDamage()
    {
        if (hp == 0) return;
        hp--;
        Instantiate(Fish.Instance.blood, transform.position, Quaternion.identity);
        if (hp == 0)
        {
            StopAllCoroutines();
            GameC.Instance.LevelEnd(true);

            transform.DORotate(transform.forward * 270f, 1f);
            transform.DOJump(transform.position + transform.up * 0.5f, 2, 1, 0.5f)
                .OnComplete(() =>
                {
                    transform.DOScale(Vector3.zero, 5f)
                    .OnComplete(() => Destroy(gameObject));
                });
        }
    }

    private void OnDisable()
    {
        GameC.Instance.OnLevelEnd -= End;
    }
}
