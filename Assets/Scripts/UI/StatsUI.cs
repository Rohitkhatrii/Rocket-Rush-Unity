using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour {



    [SerializeField] private TextMeshProUGUI statsTextMesh;              // we are using [SerializeField] because we want to assign the TextMeshProUGUI component in the inspector.
    [SerializeField] private GameObject speedUpArrowGameObject;
    [SerializeField] private GameObject speedDownArrowGameObject;           // [SerializeField] is used to make the variable visible in the inspector.
    [SerializeField] private GameObject speedLeftArrowGameObject;
    [SerializeField] private GameObject speedRightArrowGameObject;
    [SerializeField] private Image fuelImage;



    private void Update() {
        UpdateStatsTextMesh();                         // we are keeping it in Update method because we want to update the stats every frame.
    }

    private void UpdateStatsTextMesh() {
        speedUpArrowGameObject.SetActive(Lander.Instance.GetSpeedY() >= 0);              // SetActive is Built- in method which takes exactly one parameter which is a boolean value true or false.
        speedDownArrowGameObject.SetActive(Lander.Instance.GetSpeedY() < 0);
        speedRightArrowGameObject.SetActive(Lander.Instance.GetSpeedX() >= 0);
        speedLeftArrowGameObject.SetActive(Lander.Instance.GetSpeedX() < 0);

        fuelImage.fillAmount = Lander.Instance.GetFuelAmountNormalized();             // fillAmount is a built-in property of Image class. // this line means we are feeding normalized fuel amount to the fillAmount property of the fuelImage which is a UI Image component. 

        statsTextMesh.text =                                       // we are updating the text of the statsTextMesh
            GameManager.Instance.GetLevelNumber() + "\n" + 
            GameManager.Instance.GetScore() + "\n" +                 // Instance property is used to access the GameManager class because we are using singleton pattern that means we are able to do it faster which simply means we are not doing it the slow way by using [SerializeField].
            Mathf.Round(GameManager.Instance.GetTime()) + "\n" +
            Mathf.Abs(Mathf.Round(Lander.Instance.GetSpeedX() * 10f)) + "\n" +             // used some maths functions thats it   // we used " * 10f" because Mathf.Round() rounds off so that digit gets very small like 0.1 or 0.2 so we multiplied it by 10 to get a better value.
            Mathf.Abs(Mathf.Round(Lander.Instance.GetSpeedY() * 10f));
    }

}