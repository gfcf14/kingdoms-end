using System;
using UnityEngine;

public class Curtain : MonoBehaviour
{
  [SerializeField] public GameObject wholeState;
  [SerializeField] public GameObject tornState;
  [SerializeField] public GameObject room;
  [NonSerialized] public PolygonCollider2D roomCollider;
  [NonSerialized] public Conditional condition;
  public Animator anim;
  
  void Start() {
    anim = GetComponent<Animator>();
    condition = GetComponent<Conditional>();
    roomCollider = room.GetComponent<PolygonCollider2D>();

    if (condition.conditionMet) {
      ExpandRoom();
      DisplayTornState();
    }
  }
  void Update() {}

  public void OnTriggerEnter2D(Collider2D col) {
    if (col.gameObject.CompareTag("Weapon")) {
      if (!condition.conditionMet) {
        anim.Play("curtain-tearing");

      }
    }
  }

  public void ExpandRoom() {
    roomCollider.points = Constants.expandedKingRoomPoints;
    roomCollider.offset = Vector2.zero;
  }

  public void DisplayTornState() {
    wholeState.SetActive(false);
    tornState.SetActive(true);
  }

  public void TearCurtain() {
    InGame.instance.PlaySound(Sounds.curtainTearSound, transform.position);
  }

  public void FinishTear() {
    // TODO: add modification to gamedata condition here
    ExpandRoom();
    DisplayTornState();
  }
}
