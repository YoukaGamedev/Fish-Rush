using UnityEngine;
using DG.Tweening;
using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;

public class Fish : MonoSingleton<Fish>
{
    [Header("Speed")]
    [SerializeField] private float forwardSpeed;
    [SerializeField] private float horizontalSpeed;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private SwerveInputSystem swerveInputSystem;

    [Header("Positions")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] public Transform rotationTransform;
    [SerializeField] private float clampX;

    [Serializable]
    private class FishState
    {
        public GameObject fishSkinObject;
        public int state;
        public int needVal;
    }

    [Header("States")]
    [SerializeField] private List<FishState> fishStates;
    [Range(1, 8)]
    public int state;

    [Header("Level")]
    [SerializeField] private GameObject canvasObject;
    [SerializeField] private TMPro.TextMeshProUGUI stateText;
    [SerializeField] private TMPro.TextMeshProUGUI progressText;
    [SerializeField] private GameObject finishCanvas;
    private int fishCounts;

    [Header("Scale params")]
    [SerializeField] public Transform objectToScale;
    [SerializeField] private Vector3 minScale;
    [SerializeField] private Vector3 maxScale;

    public GameObject blood;

    private bool _controlling;
    private bool _canScale;
    private int _hp;
    private float _time = 0;
    private CompositeDisposable _disposables = new CompositeDisposable();

    private void Start()
    {
        _hp = 7;
        _canScale = true;
        GameC.Instance.OnLevelStart += StartPlay;
        GameC.Instance.OnLevelEnd += End;
        if (SLS.Data.Game.Level.Value > 1)
        {
            gameObject.SetInactive();
        }
    }

    private void StartPlay()
    {
        _controlling = true;
    }

    private void OnEnable()
    {
        state = SLS.Data.Game.MaxFishLevel.Value;//GetStateForLevel();
        SetSkin();
        CheckScale();
        UpdateText();
        fishCounts = 0;
    }

    private void Update()
    {
        Move();
        if (_canScale) CheckScale();
    }

    private void Clamp()
    {
        var clampPos = playerTransform.localPosition;
        clampPos.x = Mathf.Clamp(clampPos.x, -clampX, clampX);
        playerTransform.localPosition = clampPos;
    }

    private void Move()
    {
        if (!_controlling) return;

        playerTransform.Translate((Vector3.right * horizontalSpeed * swerveInputSystem.MoveFactorX), Space.Self);

        transform.Translate(transform.forward * forwardSpeed * Time.deltaTime, Space.World);

        if (Mathf.Abs(swerveInputSystem.MoveFactorX) > 0.025 && _controlling)
            rotationTransform.Rotate(0f, swerveInputSystem.MoveFactorX * rotationSpeed * Time.deltaTime, 0f, Space.Self);
        else
            rotationTransform.localRotation = Quaternion.Lerp(rotationTransform.localRotation, Quaternion.identity, 5f * Time.deltaTime);

        rotationTransform.localRotation = ClampRotationAroundXAxis(rotationTransform.localRotation);

        Clamp();
    }


    private Quaternion ClampRotationAroundXAxis(Quaternion q)
    {
        q.x /= q.w;
        q.y /= q.w;
        q.z /= q.w;
        q.w = 1.0f;

        float angleY = 2.0f * Mathf.Rad2Deg * Mathf.Atan(q.y);

        angleY = Mathf.Clamp(angleY, -30, 30);

        q.y = Mathf.Tan(0.5f * Mathf.Deg2Rad * angleY);

        return q;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
        {
            GameC.Instance.FinishTriggered();
            Finish();
        }

        if (other.GetComponent<EnemyFish>())
        {
            var otherFish = other.GetComponent<EnemyFish>();

            if (otherFish.state > state)
                PushBack();
            else
            {
                SetFishCounts(otherFish.state);
                SetSkin();
                Eat();
                UpdateText();
                Destroy(otherFish.gameObject);
            }
        }
    }

    private void SetFishCounts(int otherFishState)
    {
        switch (otherFishState)
        {
            case 1:
                fishCounts += 2; // 6
                break;
            case 2:
                fishCounts += 4; // 12
                break;
            case 3:
                fishCounts += 9; // 27
                break;
            case 4:
                fishCounts += 16; // 48
                break;
            case 5:
                fishCounts += 25; // 75
                break;
            case 6:
                fishCounts += 36; // 108
                break;
            case 7:
                fishCounts += 49; // 147
                break;
            case 8:
                fishCounts += 64; // 192
                break;
        }

        if (fishCounts >= fishStates[state].needVal)
        {
            if (state < 8)
            {
                fishCounts -= fishStates[state].needVal;
                state++;
            }
        }
    }

    private void UpdateText()
    {
        stateText.text = (state).ToString();
        progressText.text = fishCounts.ToString() + "/" + fishStates[state].needVal.ToString();
    }

    private void Eat()
    {
        _canScale = false;
        rotationTransform
            .DOPunchScale(rotationTransform.localScale * 0.35f, 0.25f, 5)
            .OnComplete(() =>
            {
                _canScale = true;
            });
    }

    private void PushBack()
    {
        _controlling = false;
        CameraController.Instance.Shake();

        transform.DOMove(transform.position - (transform.forward * 5), 1f)
            .OnComplete(() => _controlling = true);
        rotationTransform.DOShakeRotation(0.4f, 60, 1, 40, true);//, ShakeRandomnessMode.Harmonic)
    }


    private void CheckScale()
    {
        float t = (state - 1f) / (8f - 1f);
        rotationTransform.localScale = Vector3.Lerp(minScale, maxScale, t);
    }

    private void SetSkin()
    {
        for (int i = 0; i < fishStates.Count; i++) fishStates[i].fishSkinObject.SetInactive();

        for (int i = 0; i < fishStates.Count; i++)
        {
            if (fishStates[i].state == state)
                fishStates[i].fishSkinObject.SetActive();
        }
    }

    private void Finish()
    {
        if (!_controlling) return;
        _controlling = false;
        canvasObject.SetInactive();
        transform.localEulerAngles = Vector3.zero;
        transform.DOMove(FinishObject.Instance.transform.position + Vector3.up, 1f)
            .OnComplete(() =>
            {
                state--;
                transform.DOMove(FinishObject.Instance.finishPoints[state].position, FinishObject.Instance.finishPointsTime[state])
                .OnComplete(() =>
                {
                    if (state < 7)
                    {
                        GameC.Instance.LevelEnd(true);
                    }
                    else
                    {
                        finishCanvas.SetActive();
                        Shark.Instance.StartAttack();
                        SetBossFight();
                    }

                });
            });
    }

    private void SetBossFight()
    {
        CameraController.Instance.transform.SetParent(null);
        this.FixedUpdateAsObservable()
            .Subscribe(_ =>
            {
                Debug.Log("Attack! start");
                // if (Shark.Instance.hp <= 0) return;
                // if (_hp <= 0) return;
                if (Input.GetMouseButtonDown(0) && _time == 0)
                {
                    Debug.Log("Attack!");
                    //CameraController.Instance.Shake();
                    transform.DOMove(transform.position + transform.forward * 2, 0.2f)
                    .OnComplete(() =>
                    {
                        transform.DOMove(transform.position - transform.forward * 2, 0.1f);
                    });
                    _time = .75f;

                    Shark.Instance.GetDamage();
                }

                _time -= Time.deltaTime;
                _time = Mathf.Clamp(_time, 0, 1.5f);
            })
            .AddTo(_disposables);
    }

    private void OnDestroy()
    {
        GameC.Instance.OnLevelStart -= StartPlay;
        GameC.Instance.OnLevelEnd -= End;
    }

    private void End(bool qwe)
    {
        _disposables.Clear();
        StopAllCoroutines();
        finishCanvas.SetInactive();
    }

    public void GetDamage()
    {
        if (_hp == 0) return;
        Instantiate(blood, transform.position, Quaternion.identity);
        _hp--;
        if (_hp == 0)
        {
            GameC.Instance.LevelEnd(false);

            transform.DORotate(transform.forward * 270f, 1f);
            transform.DOJump(transform.position + transform.up * 0.5f, 2, 1, 0.5f)
                .OnComplete(() =>
                {
                    transform.DOScale(Vector3.zero, 0.5f)
                    .OnComplete(() => Destroy(gameObject));
                });
        }
        CameraController.Instance.Shake();
    }
}