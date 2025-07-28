using UnityEngine;
using DG.Tweening;

public class DragAndDrop : MonoBehaviour
{
    [SerializeField] private float yVal;
    private Place _place;
    private MergeFish _mergeFish;
    private Vector3 _offset;
    private Plane _dragPlane;
    private Camera _myMainCamera;

    private void Start()
    {
        _myMainCamera = Camera.main;
        _place = transform.parent.GetComponent<Place>();
    }

    private void OnMouseDown()
    {
        _place.empty = true;
        _dragPlane = new Plane(_myMainCamera.transform.forward, transform.position);
        Ray camRay = _myMainCamera.ScreenPointToRay(Input.mousePosition);

        float planeDist;
        _dragPlane.Raycast(camRay, out planeDist);
        _offset = transform.position - camRay.GetPoint(planeDist);
    }

    private void OnMouseDrag()
    {
        Ray camRay = _myMainCamera.ScreenPointToRay(Input.mousePosition);

        float planeDist;
        _dragPlane.Raycast(camRay, out planeDist);
        transform.position = (new Vector3(camRay.GetPoint(planeDist).x, yVal, camRay.GetPoint(planeDist).z) + _offset);
    }

    private void OnMouseUp()
    {
        RaycastHit hit;
        var raycast = Physics.Raycast(transform.position, transform.TransformDirection(Vector3.down * 20), out hit, Mathf.Infinity);

        if (hit.transform.GetComponent<MergeFish>())
        {
            _mergeFish = hit.transform.GetComponent<MergeFish>();
            if (_mergeFish.level == 7)
            {
                SetPlace();
                return;
            }

            if (_mergeFish.level == transform.GetComponent<MergeFish>().level)
            {
                int lv = _mergeFish.level++;
                lv++;
                _mergeFish.place.empty = true;
                _place.empty = true;
                Merge(_mergeFish.place, lv);
                Destroy(_mergeFish.gameObject);
                Destroy(gameObject);
                return;
            }
            else
            {
                SetPlace();
            }

        }
        else
        if (hit.transform.GetComponent<Place>())
        {
            if (hit.transform.GetComponent<Place>().empty)
            {
                _place = hit.transform.GetComponent<Place>();
                transform.SetParent(_place.transform);
                transform.DOLocalMove(new Vector3(0, 4.5f, 0), 0.2f);
                _place.empty = false;
            }
            else SetPlace();
        }
        else
        {
            SetPlace();
        }
    }

    private void SetPlace()
    {
        transform.SetParent(_place.transform);
        _place.empty = false;
        transform.GetComponent<MergeFish>().place = _place;
        transform.DOLocalMove(new Vector3(0, 4.5f, 0), 0.2f);
    }

    private void Merge(Place place, int lv)
    {
        MergeField.Instance.Merge(place, lv);
    }

    // #if UNITY_EDITOR

    //     private void Update()
    //     {
    //         RaycastHit hit;
    //         var raycast = Physics.Raycast(transform.position, transform.TransformDirection(Vector3.down * 20), out hit, Mathf.Infinity);

    //         if (hit.transform.GetComponent<Place>())
    //         {
    //             Debug.Log("Nice!!!");
    //         }
    //         Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.down * 20), Color.red);
    //     }

    // #endif
}
