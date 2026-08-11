using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour {



    private const float GRAVITY_NORMAL = 0.7f;


    public static Lander Instance { get; private set; }            // A static property creating a Singleton: globally accessible to read (get), but protected from outside modification (private set).


    public event EventHandler OnUpForce;                     // we made some events // events has listeners // delegate stores a method in it , also note that the delegate's parameters are same as the stored method's parameters.
    public event EventHandler OnRightForce;
    public event EventHandler OnLeftForce;
    public event EventHandler OnBeforeForce;
    public event EventHandler OnCoinPickup;
    public event EventHandler OnFuelPickup;
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs {
        public State state;
    }
    public event EventHandler<OnLandedEventArgs> OnLanded;               // event which sends extra data to the listener
    public class OnLandedEventArgs : EventArgs {                          // made a class for the extra data          
        public LandingType landingType;                                 // we are creating a field for enum named LandingType.
        public int score;
        public float dotVector;
        public float landingSpeed;
        public float scoreMultiplier;
    }

    public enum LandingType {
        Success,
        WrongLandingArea,
        TooSteepAngle,
        TooFastLanding,
    }

    public enum State {
        WaitingToStart,
        Normal,
        GameOver,
    }

    private Rigidbody2D landerRigidbody2D;
    private float fuelAmount;
    private float fuelAmountMax = 10f;                         // 10f: value can be any according to us
    private State state;


    private void Awake() {
        Instance = this;

        fuelAmount = fuelAmountMax;                       // to start the game with full fuel.
        state = State.WaitingToStart;

        landerRigidbody2D = GetComponent<Rigidbody2D>();            // here we got the reference of Rigidbody2D class via GetComponent
        landerRigidbody2D.gravityScale = 0f;
    }

    private void FixedUpdate() {
        OnBeforeForce?.Invoke(this, EventArgs.Empty);                    //delegate definiton : it stores a method in it, here invoke is the method        // ?. checks if the event is not null and execute it further // after that Invoke method calls // this refers to current game object (Lander in the Unity Hierarchy) // EventArgs.Empty mean No extra data is being sent with the event.

        switch (state) {
            default:
            case State.WaitingToStart:
                if (GameInput.Instance.IsUpActionPressed() ||                // if any of these keys are pressed then the method runs
                    GameInput.Instance.IsLeftActionPressed() ||
                    GameInput.Instance.IsRightActionPressed() ||
                    GameInput.Instance.GetMovementInputVector2() != Vector2.zero) {
                    // Pressing any input
                    landerRigidbody2D.gravityScale = GRAVITY_NORMAL;
                    SetState(State.Normal);
                }
                break;
            case State.Normal:
                if (fuelAmount <= 0f) {                     // this if block's condition is true then it returns here only means doesnt move to next if blocks
                    // No fuel
                    return;
                }

                if (GameInput.Instance.IsUpActionPressed() ||
                    GameInput.Instance.IsLeftActionPressed() ||
                    GameInput.Instance.IsRightActionPressed() ||
                    GameInput.Instance.GetMovementInputVector2() != Vector2.zero) {
                    // Pressing any input
                    ConsumeFuel();
                }

                float gamepadDeadzone = .4f;
                if (GameInput.Instance.IsUpActionPressed() || GameInput.Instance.GetMovementInputVector2().y > gamepadDeadzone) {
                    float force = 700f;
                    landerRigidbody2D.AddForce(force * transform.up * Time.deltaTime);
                    OnUpForce?.Invoke(this, EventArgs.Empty);                            // ?. checks if the event is not null and execute it further // after that Invoke method calls // this refers to current game object (Lander in the Unity Hierarchy) // EventArgs.Empty mean No extra data is being sent with the event.      
                }
                if (GameInput.Instance.IsLeftActionPressed() || GameInput.Instance.GetMovementInputVector2().x < -gamepadDeadzone) {
                    float turnSpeed = +100f;
                    landerRigidbody2D.AddTorque(turnSpeed * Time.deltaTime);
                    OnLeftForce?.Invoke(this, EventArgs.Empty);                           // ?. checks if the event is not null and execute it further // after that Invoke method calls // this refers to current game object (Lander in the Unity Hierarchy) // EventArgs.Empty mean No extra data is being sent with the event.
                }
                if (GameInput.Instance.IsRightActionPressed() || GameInput.Instance.GetMovementInputVector2().x > gamepadDeadzone) {
                    float turnSpeed = -100f;
                    landerRigidbody2D.AddTorque(turnSpeed * Time.deltaTime);
                    OnRightForce?.Invoke(this, EventArgs.Empty);                        // ?. checks if the event is not null and execute it further // after that Invoke method calls // this refers to current game object (Lander in the Unity Hierarchy) // EventArgs.Empty mean No extra data is being sent with the event.
                }
                break;
            case State.GameOver:
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision2D) {                            // inbuilt method in Unity  // unity will call the method when the collision happens
        if (!collision2D.gameObject.TryGetComponent(out LandingPad landingPad)) {
            Debug.Log("Crashed on the Terrain!");
            OnLanded?.Invoke(this, new OnLandedEventArgs {
                landingType = LandingType.WrongLandingArea,
                dotVector = 0f,
                landingSpeed = 0f,
                scoreMultiplier = 0,
                score = 0,
            });
            SetState(State.GameOver);
            return;
        }

        float softLandingVelocityMagnitude = 4f;
        float relativeVelocityMagnitude = collision2D.relativeVelocity.magnitude;
        if (relativeVelocityMagnitude > softLandingVelocityMagnitude) {
            // Landed too hard!
            Debug.Log("Landed too hard!");
            OnLanded?.Invoke(this, new OnLandedEventArgs {
                landingType = LandingType.TooFastLanding,
                dotVector = 0f,
                landingSpeed = relativeVelocityMagnitude,
                scoreMultiplier = 0,
                score = 0,
            });
            SetState(State.GameOver);
            return;
        }

        float dotVector = Vector2.Dot(Vector2.up, transform.up);                
        float minDotVector = .90f;
        if (dotVector < minDotVector) {
            // Landed on a too steep angle!
            Debug.Log("Landed on a too steep angle!");
            OnLanded?.Invoke(this, new OnLandedEventArgs {
                landingType = LandingType.TooSteepAngle,
                dotVector = dotVector,
                landingSpeed = relativeVelocityMagnitude,
                scoreMultiplier = 0,
                score = 0,
            });
            SetState(State.GameOver);
            return;
        }

        Debug.Log("Successful landing!");

        // Calculating the score , we can use any logic to calculate score
        
        //First Calculating landingAngleScore - basically its score of landing angle
        float maxScoreAmountLandingAngle = 100;
        float scoreDotVectorMultiplier = 10f;
        float landingAngleScore = maxScoreAmountLandingAngle - Mathf.Abs(dotVector - 1f) * scoreDotVectorMultiplier * maxScoreAmountLandingAngle;

        //Now Calculating landingSpeedScore - basically its score of landing speed
        float maxScoreAmountLandingSpeed = 100;
        float landingSpeedScore = (softLandingVelocityMagnitude - relativeVelocityMagnitude) * maxScoreAmountLandingSpeed;

        Debug.Log("landingAngleScore: " + landingAngleScore);
        Debug.Log("landingspeedScore: " + landingSpeedScore);

        int score = Mathf.RoundToInt((landingAngleScore + landingSpeedScore) * landingPad.GetScoreMultiplier());

        Debug.Log("score: " + score);                 //  "score:" +   its a formating syntax
        OnLanded?.Invoke(this, new OnLandedEventArgs {
            landingType = LandingType.Success,                 // we are sending the extra data to the listener method.
            dotVector = dotVector,                          // we are sending the extra data to the listener method.
            landingSpeed = relativeVelocityMagnitude,           // we are sending the extra data to the listener method.
            scoreMultiplier = landingPad.GetScoreMultiplier(),      // we are sending the extra data to the listener method.
            score = score,                                          // we are sending the extra data to the listener method.
        });
        SetState(State.GameOver);
    }

    private void OnTriggerEnter2D(Collider2D collider2D) {                       // Built in method
        if (collider2D.gameObject.TryGetComponent(out FuelPickup fuelPickup)) {
            float addFuelAmount = 10f;
            fuelAmount += addFuelAmount;
            if (fuelAmount > fuelAmountMax) {
                fuelAmount = fuelAmountMax;                      // we are doing this because we want to limit the fuel amount to fuelAmountMax to avoid over filling of fuel
            }
            OnFuelPickup?.Invoke(this, EventArgs.Empty);
            fuelPickup.DestroySelf();                              // destroy self after pickup up fuel 
        }

        if (collider2D.gameObject.TryGetComponent(out CoinPickup coinPickup)) {
            OnCoinPickup?.Invoke(this, EventArgs.Empty);
            coinPickup.DestroySelf();
        }
    }

    private void SetState(State state) {                      // means state means the current state of the lander like Normal, GameOver, WaitingToStart
        this.state = state;                              // In coding '=' means take something from right side and assign it to left side.
        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs {
            state = state
        });
    }

    private void ConsumeFuel() {                           // made a method for fuel consumption
        float fuelConsumptionAmount = 1f;
        fuelAmount -= fuelConsumptionAmount * Time.deltaTime;
    }

    public float GetFuel() {                            // we are using this method in StatsUI.cs to get the fuel value
        return fuelAmount;
    }

    public float GetFuelAmountNormalized() {              // bascially normalized means we are converting the value of fuelAmount to a value between 0 and 1.

        return fuelAmount / fuelAmountMax;
    }

    public float GetSpeedX() {                            // we are using this method in StatsUI.cs to get the speedX value
        return landerRigidbody2D.linearVelocityX;
    }

    public float GetSpeedY() {                            // we are using this method in StatsUI.cs to get the speedY value
        return landerRigidbody2D.linearVelocityY;
    }

}
