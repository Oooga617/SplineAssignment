using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;


namespace Unity.Splines.Examples
{
    public class splineFollower : MonoBehaviour
    {
        public GameObject npc;
        [SerializeField] SplineContainer splineContainer;
        [SerializeField] SplineContainer otherSContainer;

        //speed
        public float speed = 0.2f;


        //point interpolation stuff
        [SerializeField] float t = 0f; //progression of interpolating across spline paths
        [SerializeField] float duration = 1f; //how long it will take
        [SerializeField] private float n = 0f;

        //the chance of switching roads
        public float switchChance = 0f;

        private int pathIndex = 0;
        private int nextPathIndex = 1;

        [SerializeField] Spline newSpline;

        [SerializeField] private float pointDistance = 0f;



        [SerializeField] SplinePath[] paths = new SplinePath[4];

        IEnumerator followRoad()
        {
            while (true)
            {
                t = 0f;

                while (t <= 1f)
                {
                    //get position on path with variable t
                    var pos = paths[pathIndex].EvaluatePosition(t);
                    //get direction
                    var direction = paths[pathIndex].EvaluateTangent(t);
                    //set position on path
                    transform.position = pos;
                    //set direction on path
                    transform.LookAt(pos + direction);
                    //increase how far along the line we are
                    t += speed * Time.deltaTime;
                    

                    yield return null;
                }
            }
        }

        private void Start()
        {
            setUpTransitionalPath();
            

            var localToWorldMatrix = splineContainer.transform.localToWorldMatrix;

            paths[0] = new SplinePath(new[]
            {
                new SplineSlice<Spline>(splineContainer.Splines[0], new SplineRange(0,5), localToWorldMatrix),
                //new SplineSlice<Spline>(splineContainer.Splines[1], new SplineRange(3, -5), localToWorldMatrix),
                //new SplineSlice<Spline>(splineContainer.Splines[0], new SplineRange(1,4), localToWorldMatrix),
                //new SplineSlice<Spline>(splineContainer.Splines[0], new SplineRange(2, 4), localToWorldMatrix),
            });

            paths[1] = new SplinePath(new[]
            {
                new SplineSlice<Spline>(splineContainer.Splines[2], new SplineRange(0, 2), localToWorldMatrix),

            });

            paths[2] = new SplinePath(new[]
            {
                new SplineSlice<Spline>(splineContainer.Splines[1], new SplineRange(2, 5), localToWorldMatrix),

            });

            StartCoroutine("followRoad");
        }

        private void Update()
        {
            pointDistance = calculatePointDistance();

            if (t >= 0.3f && pathIndex == 0)
            {
                pathIndex = nextPathIndex;
                t = 0;
            }
                


        }

        float calculatePointDistance()
        {
            Spline spline1 = splineContainer.Splines[0];
            BezierKnot knot1 = spline1[1];
            Vector3 point = knot1.Position;
            float distance = Vector3.Distance(point, transform.position);

            return distance;
        }


        void setUpTransitionalPath()
        {
            Spline spline1 = splineContainer.Splines[0];
            Spline spline2 = splineContainer.Splines[1];
            

            BezierKnot knot1 = spline1[1];
            BezierKnot knot2 = spline2[2];

            newSpline.Add(knot1);
            newSpline.Add(knot2);

            SplineUtility.AddSpline(splineContainer, newSpline);
            //otherSContainer.AddSpline(newSpline);
            //otherSContainer.AddSpline(BezierKnot.splineContainer.Splines[0])
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("switch"))
            {
                switch (pathIndex)
                {
                    case 0:
                        nextPathIndex = 1;
                        break;
                    case 1:
                        nextPathIndex = 2;
                        break;
                }
               
            }
        }

       





        /*// Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            var container1Transform = container1.transform.localToWorldMatrix;
            // Create a SplinePath from a subset of Splines
            path = new SplinePath(new[]
            {
                new SplineSlice<Spline>(container1.Splines[1], new SplineRange(0, 4), container1Transform),
 
            });
        }

        // Update is called once per frame
        void Update()
        {

        }*/
    }
}


