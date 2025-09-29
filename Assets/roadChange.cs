using System.Collections;
using System.Collections.Generic;
using Unity.Splines.Examples;
using UnityEngine;
using UnityEngine.Splines;

public class roadChange : MonoBehaviour
{
    public GameObject follower;

    public SplineContainer roads;

    public List<int> roadsList;

    [SerializeField] public int roadIndex = 0;

    private void Start()
    {
        //follower.GetComponent<splineFollower>().hitRoadSwitch(roads[roadsList[roadIndex]]);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("player"))
        {
            //follower.GetComponent<splineFollower>().hitRoadSwitch(roads[roadsList[roadIndex]]);
        }
    }
}
