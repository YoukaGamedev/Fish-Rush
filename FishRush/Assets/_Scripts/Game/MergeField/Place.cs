using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Place : MonoBehaviour
{
    [SerializeField] private GameObject spriteObject;
    public bool empty;
    public int id;

    private void ActivateBubble()
    {
        spriteObject.SetActive();
    }

    public void Spawn(MergeFish character)
    {
        character.place = this;
        //character = Instantiate(character, transform);
        character.transform.localPosition = new Vector3(0, 4.5f, 0);
        empty = false;
    }
}
