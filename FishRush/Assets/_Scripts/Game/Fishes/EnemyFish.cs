using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyFish : MonoBehaviour
{
    private float moveSpeed;
    [SerializeField] private float minSpeed;
    [SerializeField] private float maxSpeed;
    [SerializeField] private Image image;
    [SerializeField] private Transform canvasTransform;
    public int level;
    public int state;

    [System.Serializable]
    private class FishState
    {
        public GameObject fishSkinObject;
        public int state;
    }

    [Header("States")]
    [SerializeField] private List<FishState> fishStates;

    [Header("Scale params")]
    [SerializeField] public Transform objectToScale;
    [SerializeField] private Vector3 minScale;
    [SerializeField] private Vector3 maxScale;

    [SerializeField] private TMPro.TextMeshProUGUI levelText;
    private float yVal;

    private void Start()
    {
        yVal = 0;
        FishesMover.Instance.enemies.Add(this);
        Init();
    }

    private void Init()
    {
        SetSkin();
        SetScale();
        SetSpeed();
        SetColor();
        UpdateText();
    }

    private void SetSkin()
    {
        state = GetStateForLevel();

        for (int i = 0; i < fishStates.Count; i++) fishStates[i].fishSkinObject.SetInactive();

        for (int i = 0; i < fishStates.Count; i++)
        {
            if (fishStates[i].state == state)
            {
                fishStates[i].fishSkinObject.SetActive();
            }
        }
    }

    private void SetSpeed()
    {
        float t = (state - 1f) / (8f - 1f);
        moveSpeed = Mathf.Lerp(minSpeed, maxSpeed, t);
    }

    private void SetScale()
    {
        float t = (state - 1f) / (8f - 1f);
        objectToScale.localScale = Vector3.Lerp(minScale, maxScale, t);
    }

    private int GetStateForLevel()
    {
        level = Random.Range(1, fishStates.Count);
        return level;
    }

    public void Move()
    {
        transform.Translate(transform.up * yVal + transform.forward * moveSpeed * Time.deltaTime, Space.World);
        SetColor();
    }

    private void SetColor()
    {
        if (Fish.Instance.state >= state)
            image.color = Color.green;
        else
            image.color = Color.red;
    }

    private void FinishMove()
    {
        transform.Translate(transform.forward * moveSpeed * Time.deltaTime, Space.World);
    }

    private void UpdateText()
    {
        levelText.text = state.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish")) Fihish();
    }

    private void Fihish()
    {
        yVal = 0.2f;
    }

        void OnDestroy()
    {
        if (FishesMover.Instance != null)
            FishesMover.Instance.enemies.Remove(this);
    }
}
