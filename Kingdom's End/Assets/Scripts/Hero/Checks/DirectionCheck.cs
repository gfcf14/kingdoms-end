using UnityEngine;

public class DirectionCheck : MonoBehaviour {
  [SerializeField] public string direction = "";
  void Start() {}
  void Update() {}

  private void OnTriggerEnter2D(Collider2D col) {
    Hero hero = Hero.instance;

    if (direction == "front" && col.CompareTag("Incline")) {
      Hero.instance.EnterIncline(col);
    }

    if (direction == "front" && col.CompareTag("Floor") && !col.isTrigger) {
      hero.airEdgeCheckScript.HandleFrontFloorContact(Hero.instance, GetComponent<Collider2D>());
    }

    if (col.CompareTag("Wall") && hero.isHurt == 3 && !hero.isGrounded && !hero.isSlammed && (hero.blockedDirection == "" || direction == "back")) {
      string blockedDirection = direction == "front"
        ? (hero.isFacingLeft ? "left" : "right")
        : direction == "back"
          ? (hero.isFacingLeft ? "right" : "left")
          : "";
      hero.Bump(specificBlockDirection: blockedDirection, isBackWallContact: direction == "back");
    }

    // wall contact at the feet is not ground support; floor contact still is.
    bool isLandingObject = Helpers.IsValueInArray(Constants.landingObjects, col.tag);
    if ((isLandingObject || col.CompareTag("Wall")) && !(direction == "bottom" && col.CompareTag("Wall"))) {
      if (direction == "bottom") {
        Hero.instance.SetGroundContact(col, true);
      } else if (direction == "top") {
        Hero.instance.SetCeilingContact(col, true);
      } else {
        Hero.instance.SetCollisionDirection(direction, true);
        if (direction == "front" || direction == "back") {
          Hero.instance.SetHorizontalContact(col, direction, true);
        }
      }

      if (direction == "bottom" && col.tag == "Floor") {
        if (Hero.instance.isFallingSlammed == true) { // transitions slam sequence from falling to recover
          Hero.instance.isFallingSlammed = false;
        } else if (Hero.instance.currentHP == 0) { // starts the dead throwback animation
          Hero.instance.ClearInvulnerability();
          Hero.instance.isDead = 2;
        }
      }
    }
  }

  private void OnTriggerExit2D(Collider2D col) {
    if (direction == "front" && col.CompareTag("Incline")) {
      Hero.instance.ExitIncline(col);
    }

    bool isLandingObject = Helpers.IsValueInArray(Constants.landingObjects, col.tag);
    if ((isLandingObject || col.CompareTag("Wall")) && !(direction == "bottom" && col.CompareTag("Wall"))) {
      if (direction == "bottom") {
        Hero.instance.SetGroundContact(col, false);
      } else if (direction == "top") {
        Hero.instance.SetCeilingContact(col, false);
      } else {
        Hero.instance.SetCollisionDirection(direction, false);
        if (direction == "front" || direction == "back") {
          Hero.instance.SetHorizontalContact(col, direction, false);
        }
      }
    }
  }
}
