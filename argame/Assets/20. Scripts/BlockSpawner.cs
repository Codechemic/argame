
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;
using UnityEngine.XR.ARSubsystems;
using TMPro;

public class BlockSpawner : MonoBehaviour
{
    ARRaycastManager rayManager;
    public GameObject marker;
    public GameObject blockprefab;
    public TextMeshProUGUI blockText;

    List<GameObject> blockList = new List<GameObject>();

    int spawnCount = 0;
    int destroyCount = 0;

    void Start()
    {
        rayManager = GetComponent<ARRaycastManager>();
        marker.SetActive(false);
        blockText.text = "0/5";
    }

    void Update()
    {
        DetectPlane();
        CheckBlock();
    }

    void DetectPlane()
    {
        Vector2 center = new Vector2(Screen.width / 2, Screen.height / 2);

        List<ARRaycastHit> hits = new List<ARRaycastHit>();

        if (rayManager.Raycast(center, hits, TrackableType.Planes))
        {
            marker.SetActive(true);
            marker.transform.position = hits[0].pose.position;
        }
        else
        {
            marker.SetActive(false);
        }
    }

    public void SpawnBlock()
    {
        if (!marker.activeSelf) return;
        if (spawnCount == 5) return;

        GameObject go = Instantiate(blockprefab, marker.transform.position, marker.transform.rotation);

        blockList.Add(go);
        spawnCount++;
        blockText.text = $"{spawnCount}/5";
    }

    void CheckBlock()
    {
        int count = blockList.Count;
        if (count == 0) return;

        int index = 0;

        foreach (var go in blockList)
        {
            if (go == null)
            {
                blockList.RemoveAt(index);
                destroyCount++;
                return;
            }

            index++;
        }
    }
}
