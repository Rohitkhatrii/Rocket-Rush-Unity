using UnityEngine;

public class LandingPad : MonoBehaviour {


    [SerializeField] private int scoreMultiplier;               // [SerializeField] lets the variable visible and editable in inspector



    public int GetScoreMultiplier() {
        return scoreMultiplier;
    }

}