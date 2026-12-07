using UnityEngine;

public class Transporter : MonoBehaviour {
  public Vector2 transportLocation;
  public string forceDirection = "";
  void Start() {}
  void Update() {}

  public void OnTriggerEnter2D(Collider2D col) {
    if (col.gameObject.CompareTag("Hero")) {
      if (forceDirection != "") {
        Hero.instance.flipToPosition = forceDirection;
      }

      Hero.instance.TransportViaPortal(transportLocation);
      
      // TODO: consider changing sound type based on different transporter usages
      InGame.instance.PlaySound(Helpers.GetOrException(Sounds.portalSounds, "entrance"), transform.position);
    }
  }
}
