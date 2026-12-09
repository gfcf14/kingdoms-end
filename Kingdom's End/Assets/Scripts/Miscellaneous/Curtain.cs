using UnityEngine;

public class Curtain : MonoBehaviour
{
  [SerializeField] public GameObject wholeState;
  [SerializeField] public GameObject tornState;
  public Animator anim;
  
  void Start() {
    anim = GetComponent<Animator>();

    // TODO: come up with a Condition script to attach to each element who would show conditionally
    //       to determine if the curtains should show whole or torn
  }
  void Update() {}

  public void OnTriggerEnter2D(Collider2D col) {
    if (col.gameObject.CompareTag("Weapon")) {
      // TODO: come up with a Condition script to attach to each element who would show conditionally
      //       to then allow the hit based on a condition
      anim.Play("curtain-tearing");
    }
  }

  public void DisplayTornState() {
    wholeState.SetActive(false);
    tornState.SetActive(true);
  }

  public void TearCurtain() {
    InGame.instance.PlaySound(Sounds.curtainTearSound, transform.position);
  }

  public void FinishTear() {
    // TODO: perform the following:
    // - remove Curtain collider if possible
    // - capture the King's Bedroom room beforehand to modify its dimensions (should not show the part after the curtain before tearing)
    // - set up the condition

    DisplayTornState();
  }
}
