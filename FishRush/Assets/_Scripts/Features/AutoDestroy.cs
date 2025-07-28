using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float sec = 1;

    private void OnEnable()
    {
        Destroy(gameObject, sec);
    }
}