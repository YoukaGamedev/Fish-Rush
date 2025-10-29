using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishesMover : MonoSingleton<FishesMover>
{
    public List<EnemyFish> enemies;
    private bool _move;
    private void Start()
    {
        _move = false;
        GameC.Instance.OnLevelStart += MoveActivate;
    }

    private void Update()
    {
        if (!_move) return;

        for(int i = 0; i < enemies.Count; i++)
            enemies[i].Move();
    }

    private void MoveActivate()
    {
        _move = true;
    }

    private void OnDisable()
    {
        GameC.Instance.OnLevelStart -= MoveActivate;
    }


}
