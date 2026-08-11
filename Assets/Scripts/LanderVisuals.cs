using UnityEngine;

public class LanderVisuals : MonoBehaviour {


    [SerializeField] private ParticleSystem leftThrusterParticleSystem;
    [SerializeField] private ParticleSystem middleThrusterParticleSystem;
    [SerializeField] private ParticleSystem rightThrusterParticleSystem;
    [SerializeField] private GameObject landerExplosionVfx;


    private Lander lander;


    private void Awake() {
        lander = GetComponent<Lander>();

        lander.OnUpForce += Lander_OnUpForce;                           // += → Subscribe (attach) a method to the event. // basically storing right side thing into the left side thing
        lander.OnLeftForce += Lander_OnLeftForce;
        lander.OnRightForce += Lander_OnRightForce;
        lander.OnBeforeForce += Lander_OnBeforeForce;

        SetEnabledThrusterParticleSystem(leftThrusterParticleSystem, false);                  // arguements passed for the method 'SetEnabledThrusterParticleSystem'
        SetEnabledThrusterParticleSystem(middleThrusterParticleSystem, false);
        SetEnabledThrusterParticleSystem(rightThrusterParticleSystem, false);
    }

    private void Start() {
        lander.OnLanded += Lander_OnLanded;
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e) {
        switch (e.landingType) {
            case Lander.LandingType.TooFastLanding:                   // These all 3 cases do the same thing. 
            case Lander.LandingType.TooSteepAngle:
            case Lander.LandingType.WrongLandingArea:
                // Crash!
                Instantiate(landerExplosionVfx, transform.position, Quaternion.identity);               // arguements passed for the method 'Instantiate' 
                gameObject.SetActive(false);                                      // this makes the lander invsible
                break; 
        }
    }
 
    private void Lander_OnBeforeForce(object sender, System.EventArgs e) {               // this is the attached method to the event // the delegate's parameters are same as the stored method's parameters.
        SetEnabledThrusterParticleSystem(leftThrusterParticleSystem, false);           // arguements passed for the method 'SetEnabledThrusterParticleSystem'
        SetEnabledThrusterParticleSystem(middleThrusterParticleSystem, false);
        SetEnabledThrusterParticleSystem(rightThrusterParticleSystem, false);
    }

    private void Lander_OnRightForce(object sender, System.EventArgs e) {              // this is the attached method to the event
        SetEnabledThrusterParticleSystem(leftThrusterParticleSystem, true);
    }

    private void Lander_OnLeftForce(object sender, System.EventArgs e) {                // this is the attached method to the event
        SetEnabledThrusterParticleSystem(rightThrusterParticleSystem, true);
    }

    private void Lander_OnUpForce(object sender, System.EventArgs e) {                  // this is the attached method to the event
        SetEnabledThrusterParticleSystem(leftThrusterParticleSystem, true);
        SetEnabledThrusterParticleSystem(middleThrusterParticleSystem, true);
        SetEnabledThrusterParticleSystem(rightThrusterParticleSystem, true);
    }

    private void SetEnabledThrusterParticleSystem(ParticleSystem particleSystem, bool enabled) {              // here we made a method and wrote parameters also
        ParticleSystem.EmissionModule emissionModule = particleSystem.emission;
        emissionModule.enabled = enabled;
    }

}