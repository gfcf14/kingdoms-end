using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Wall : MonoBehaviour {
  [NonSerialized] public bool isEnemyWall;
  void Start() {
    isEnemyWall = gameObject.name.Contains("EnemyWalls");
  }
  void Update() {}

  // returns which side of the hero the wall is on (1 = right, -1 = left)
  // , to push the hero away from the wall and block input toward it
  private int GetWallSide(Collider2D heroProbe) {
    float horizontalOffset = heroProbe.bounds.center.x - Hero.instance.heroCollider.bounds.center.x;
    if (Mathf.Abs(horizontalOffset) > 0.01f) {
      return horizontalOffset > 0f ? 1 : -1;
    }

    if (heroProbe.gameObject.name == "DirectionCheck-Front") {
      return Hero.instance.direction;
    }

    if (heroProbe.gameObject.name == "DirectionCheck-Back") {
      return -Hero.instance.direction;
    }

    return Hero.instance.direction;
  }

  private void OnCollisionEnter2D(Collision2D col) {
    if (!isEnemyWall) {
      if (col.collider.name == "ProximityCheck") {
        Physics2D.IgnoreCollision(col.collider, GetComponent<TilemapCollider2D>());
      }
      else {
        Debug.Log("colliding with " + col.collider.name);
      }
    }
  }

  private void OnTriggerEnter2D(Collider2D col) {
    if (!isEnemyWall) {
      GameObject objectColliding = col.gameObject;
      string colName = objectColliding.name;
      int wallSide = GetWallSide(col);
      Hero hero = Hero.instance; // reuse the Hero reference while selecting the back-wall response

      if (colName == "DirectionCheck-Front") {
        Hero.instance.airEdgeCheckScript.HandleFrontWallContact(Hero.instance, col, wallSide);
      } else if (colName == "DirectionCheck-Back" &&
                 !hero.isGrounded &&
                 !(hero.isHurt == 3 && hero.isFacingLeft)) {
        // let DirectionCheck handle the left-facing hurt slam; other airborne back contacts bump away
        Debug.Log("bump from back");
        hero.Bump(bumpX: -wallSide * hero.heroWidth / 4, specificBlockDirection: wallSide > 0 ? "right" : "left");
      } else if (colName == "WeaponCollider" && Hero.instance.isDropKicking) {
        Hero.instance.FinishActionFromWallBump(wallSide);
      } else {
        Debug.Log("wall collided with " + colName);
      }
    }
  }
}
