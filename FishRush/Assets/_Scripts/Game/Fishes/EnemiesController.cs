using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class EnemiesController : MonoBehaviour
{
    [SerializeField] private EnemyFish enemyFish;
    [SerializeField] private int height;
    [SerializeField] private int width;
    [SerializeField] private float deltaX;
    [SerializeField] private float deltaY;
    [SerializeField] private float randomVal;
    [SerializeField] private List<EnemyFish> enemiesFish;
    [SerializeField] private Transform clearTransform;
    [SerializeField] private Transform spawnedObjectsParent;
    [SerializeField] private int Yval = 1;
    private Transform parent;

#if UNITY_EDITOR
    [ContextMenu("Spawn")]
    private void SpawnFishes()
    {
        DestroyFishes();
        parent = Instantiate(clearTransform);
        parent.transform.position = transform.position;
        parent.SetParent(spawnedObjectsParent);
        var sp = Vector3.zero;

        for (int y = 0; y < height; ++y)
        {
            for (int x = 0; x < width; ++x)
            {
                sp = new Vector3(x * deltaX + Random.Range(-randomVal, randomVal), Yval, y * deltaY + Random.Range(-randomVal, randomVal));
                var t = ObjectInstantiate(enemyFish.gameObject, sp, parent);
                t.transform.localPosition = sp;
                //t.transform.localEulerAngles = new Vector3(0, Random.Range(-360, 360), 0);
                enemiesFish.Add(t.GetComponent<EnemyFish>());
            }
        }
    }

    private GameObject ObjectInstantiate(GameObject obj, Vector3 pos, Transform parent)
    {
        GameObject instantiatedObject;
        var _objectToArrayPrefabPath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(obj);
        GameObject _objecttoArrayPrefab = (GameObject)AssetDatabase.LoadAssetAtPath(_objectToArrayPrefabPath, typeof(GameObject));
        instantiatedObject = (GameObject)PrefabUtility.InstantiatePrefab(_objecttoArrayPrefab, parent);
        instantiatedObject.transform.localPosition = pos;
        return instantiatedObject;
    }
#endif

    private void DestroyFishes()
    {
        for (int i = 0; i < enemiesFish.Count; i++) DestroyImmediate(enemiesFish[i].gameObject);
        enemiesFish.Clear();

        if (parent != null) DestroyImmediate(parent.gameObject);
    }
}