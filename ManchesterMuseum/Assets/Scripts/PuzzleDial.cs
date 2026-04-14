//most of this code came from a tutorial on YouTube: https://www.youtube.com/watch?v=0eM5molItfE
//However, I did get some help from Daniel Day who provided me with the missing piece to make this
//user friendly.  Thanks Daniel! ~Allen

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleDial : MonoBehaviour
{
    private Camera myCam;
    private Vector3 screenPos;
    private float angleOffset;
    private Collider2D col;
    public int CurrentHeading { get; private set; }
    [SerializeField] private DialChecker dialChecker;

    private void Start()
    {
        myCam = Camera.main;
        col = GetComponent<Collider2D>();
        dialChecker = GetComponentInParent<DialChecker>();
    }

    private void Update()
    {
        Vector3 mousePos = myCam.ScreenToWorldPoint(Input.mousePosition);
        if (Input.GetMouseButtonDown(0))
        {
            if (col == Physics2D.OverlapPoint(mousePos))
            {
                screenPos = myCam.WorldToScreenPoint(transform.position);
                Vector3 vec3 = Input.mousePosition - screenPos;
                angleOffset = (Mathf.Atan2(transform.right.y, transform.right.x) - Mathf.Atan2(vec3.y, vec3.x)) * Mathf.Rad2Deg;
            }
        }
        if (Input.GetMouseButton(0))
        {
            if (col == Physics2D.OverlapPoint(mousePos))
            {
                Vector3 vec3 = Input.mousePosition - screenPos;
                float angle = Mathf.Atan2(vec3.y, vec3.x) * Mathf.Rad2Deg;
                int index = Mathf.RoundToInt((angle + angleOffset) / 360.0f * 8) % 8; // is  modded
                transform.rotation = Quaternion.Euler(0, 0, index * 360.0f / 8);
                //ConvertHeadingToValue();
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            if (col == Physics2D.OverlapPoint(mousePos))
            {
                ConvertHeadingToValue();
                GetRotation();
                dialChecker.CheckForMatch();

            }
        }
    }
    //this function is used to convert the object's current rotation into a simple value to check for puzzle completion
    private void ConvertHeadingToValue()
    {
        int z = Mathf.RoundToInt(transform.eulerAngles.z);
        switch (z)
        {
            case 0:
                CurrentHeading = 0;
                break;
            case 315:
                CurrentHeading = 1;
                break;
            case 270:
                CurrentHeading = 2;
                break;
            case 225:
                CurrentHeading = 3;
                break;
            case 180:
                CurrentHeading = 4;
                break;
            case 135:
                CurrentHeading = 5;
                break;
            case 90:
                CurrentHeading = 6;
                break;
            case 45:
                CurrentHeading = 7;
                break;
            default:
                CurrentHeading = 0;
                Debug.Log("Default Case used");
                break;
        }
        Debug.Log("CurrentHeading is " + CurrentHeading);
    }

    private void GetRotation()
    {
        Debug.Log("Rotation is " + transform.eulerAngles.z);
    }
}
