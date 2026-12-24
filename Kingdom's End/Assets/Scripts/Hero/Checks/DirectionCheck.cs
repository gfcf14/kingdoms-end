using UnityEngine;

public class DirectionCheck : MonoBehaviour {
  [SerializeField] public string direction = "";
  void Start() {}
  void Update() {}

  private void OnTriggerEnter2D(Collider2D col) {
    if (direction == "front" && col.CompareTag("Incline")) {
      Hero.instance.EnterIncline(col);
    }

    if (direction == "front" && col.CompareTag("Floor") && !col.isTrigger) {
      Hero.instance.airEdgeCheckScript.HandleFrontFloorContact(Hero.instance, GetComponent<Collider2D>());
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

      if (direction == "back" && col.tag == "Wall") { // starts the slam sequence
        // only the left-facing airborne hurt throwback uses the back-wall slam response
        bool shouldSlam = Hero.instance.isHurt == 3 && Hero.instance.isFacingLeft;
        if (shouldSlam) {
          // use the physics body's pose as the authoritative starting point for the correction
          Vector2 bodyPositionBeforeSlam = Hero.instance.body.position;
          Hero.instance.body.linearVelocity = Vector2.zero;
          // disable interpolation while teleporting so the rendered Hero follows the physics body
          Hero.instance.body.interpolation = RigidbodyInterpolation2D.None;
          Hero.instance.isSlammed = true;
          // move a full Hero width away from the wall to clear the enclosure
          Vector2 slamPosition = bodyPositionBeforeSlam + Vector2.right * (Hero.instance.heroWidth * Hero.instance.direction);
          Hero.instance.body.position = slamPosition;
          Hero.instance.transform.position = slamPosition;
        }
      } else if (direction == "bottom" && col.tag == "Floor") {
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
