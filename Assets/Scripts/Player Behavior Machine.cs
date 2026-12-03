using UnityEngine;

public class PlayerBehaviorMachine : MonoBehaviour
{
    //validated data enum
    public enum playerState
    {
        RED,
        BLUE,
        GREEN
    }

    playerState myState = playerState.GREEN;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        switch(myState)
        {
            case playerState.BLUE:
                Debug.Log("BLUE");
                return;
            case playerState.RED:
                Debug.Log("RED");
                return;
            case playerState.GREEN:
                Debug.Log("GREEN");
                return;
            default:
            Debug.Log("CASE NOT FOUND, ERR");
            return;
        }
    }
}