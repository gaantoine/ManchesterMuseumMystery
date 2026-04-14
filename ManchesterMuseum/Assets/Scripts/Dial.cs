using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Dial : MonoBehaviour
{
    float dialAngle = 0;
    int numberOfPossibleValues = 20;
    Vector2 mouseStartDirection = Vector2.zero;
    Vector2 mouseEndDirection = Vector2.zero;

    [SerializeField] Image dial;
    [SerializeField] AudioSource dialClick;
    bool isDialResetting = false;
    float lockoutMaxTimer;
    float lockoutTimer;

    int currentCodeIndex = 0;
    List<int> goalCode = new();
    int goalCodeLength;
    int lastIndex;
    int stepCount;

    float clickMaxTimer;
    float clickTimer;
    float resetAngle;

    void Start()
    {

        //goalCodeLength = (int)GameMaster.GetDifficulty();
        for(int i = 0; i < goalCodeLength; i++)
        {
            goalCode.Add(Random.Range(1, numberOfPossibleValues));
        }

        //lockoutMaxTimer = GameMaster.GetTotalTime() / 20.0f;
        lockoutTimer = lockoutMaxTimer;

        clickMaxTimer = lockoutMaxTimer /2.0f;
        clickTimer = 0;
        // Debug.Log(goalCode[0].ToString() + " " + goalCode[1].ToString() + " " + goalCode[2].ToString());
    }

    void Update()
    {
        handleRotation();

        int index = Mathf.RoundToInt(dialAngle / 360.0f * numberOfPossibleValues) % numberOfPossibleValues; // is  modded
        dial.transform.rotation = Quaternion.Euler(0, 0, index * 360.0f / numberOfPossibleValues);

        handleCodeCheck(index);

        if (isDialResetting)
        {
            lockoutTimer -= Time.deltaTime;
            if (lockoutTimer <= 0)
            {
                lockoutTimer = lockoutMaxTimer;
                isDialResetting = false;
                dial.color = Color.white;
            }
        }
        else if(clickTimer > 0)
        {
            clickTimer -= Time.deltaTime;
            if(clickTimer <= 0)
            {
                dial.color = Color.white;
            }
        }
            lastIndex = index;
    }

    void handleRotation()
    {   
        Vector3 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseEndDirection = (mousepos - dial.transform.position).normalized;

        if (isDialResetting)
        {
            // dialAngle = Mathf.MoveTowardsAngle(dialAngle, 0, resetAngle * Time.deltaTime / lockoutMaxTimer);
            dialAngle = 0;
            Debug.Log("resetting:" + dialAngle);
        }
        else if (Input.GetMouseButton(0)) //&& GameMaster.GetGameState() == Game.State.RUNNING)
        {
            dialAngle += Vector2.SignedAngle(mouseStartDirection, mouseEndDirection);
        }
        dialAngle = Mathf.Repeat(dialAngle, 360.0f);

        mouseStartDirection = mouseEndDirection;
    }

    bool success = false;
    void handleCodeCheck(int index)
    {
        if (isDialResetting)
        {
            return;
        }
        if (currentCodeIndex == goalCodeLength)
        {
            if(!success){
                //GameMaster.GameSucceeded();
                success = true;
            }
            return;
        }

        int currentDirection = currentCodeIndex % 2 == 0 ? -1 : 1;
        int halfNumberOfPossibleValues = numberOfPossibleValues/2;
        int changeDelta = ((int)Mathf.Repeat(index - lastIndex + halfNumberOfPossibleValues, numberOfPossibleValues) -halfNumberOfPossibleValues) * -currentDirection;
        stepCount += changeDelta;

        int lastGoal = currentCodeIndex <= 0 ? 0 : goalCode[currentCodeIndex - 1];
        int currentGoal = goalCode[currentCodeIndex];
        int stepsToTarget = (int)Mathf.Repeat((currentGoal - lastGoal) * currentDirection, numberOfPossibleValues);
        Debug.Log(stepsToTarget + " stepcount: " + stepCount + " delta: " + changeDelta + " last: " + lastIndex + " current: " + index + " " + currentDirection);
        if (stepCount < 0 || stepCount > stepsToTarget)
        {
            ResetDial();

        }
        else if (stepCount == stepsToTarget)
        {
            Click();
            currentCodeIndex++;
            stepCount = 0;
        }
    }

    void Click()
    {
        Debug.Log("Click " + dialAngle);
        dialClick.Play();
        dial.color = Color.green;
        clickTimer = clickMaxTimer;
    }

    void ResetDial()
    {
        Debug.Log("Resetting");
        isDialResetting = true;
        currentCodeIndex = 0;
        stepCount = 0;
        // beep sound goes here.
        resetAngle = dialAngle;
        gameObject.GetComponent<AudioSource>().Play();
        dial.color = Color.red;
    }

}
