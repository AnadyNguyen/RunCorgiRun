using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

public class TimedObjectPlacer : MonoBehaviour
{
    public GameObject TimedObjectPrefab;

    public float MinimumSecondsToWait = 1f;
    public float MaximumSecondsToWait = 3f;
    
    private bool isOkToCreate = true;
    public bool isActive = false;
    private Coroutine countdownCoroutine;
    
    public void Update()
    {
        if (!isActive) return;
        
        if (isOkToCreate)
        {
            countdownCoroutine = StartCoroutine(CountdownUntilCreation());
        }
    }

    public void StartPlacing()
    {
        isActive = true;
        isOkToCreate = true;
    }

    public void StopPlacing()
    {
        isActive = false;
        isOkToCreate = false;
        
        if (countdownCoroutine != null) StopCoroutine(countdownCoroutine);

        CleanupPlacedObjects();
    }

    private void CleanupPlacedObjects()
    {
        List<GameObject> placedObjects = GameObject.FindGameObjectsWithTag(TimedObjectPrefab.tag).ToList();

        for (int i = 0; i < placedObjects.Count; i++)
        {
            Destroy(placedObjects[i]);
        }
    }

    IEnumerator CountdownUntilCreation()
    {
        isOkToCreate = false;
        float secondsToWait = Random.Range(MinimumSecondsToWait, MaximumSecondsToWait);
        yield return new WaitForSeconds(secondsToWait);
        Place();
        isOkToCreate = true;
    }
    
    protected virtual void Place()
    {
        Instantiate(TimedObjectPrefab, SpawnTools.RandomLocationWorldSpace(), Quaternion.identity);
    }
}
