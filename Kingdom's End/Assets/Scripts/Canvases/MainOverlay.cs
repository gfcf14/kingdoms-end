using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class MainOverlay : MonoBehaviour {
  private Animator anim;
  public Image areaImage;
  public float timeOnFade = 0;

  [SerializeField] GameObject[] sceneAnchorers;
  [SerializeField] GameObject grid;

  public void AssignTilemaps() {
    InGame.instance.globalGradients.skyTilemap = grid.transform.Find("Sky").GetComponent<Tilemap>();
    InGame.instance.globalGradients.cloudsTilemap = grid.transform.Find("Clouds").GetComponent<Tilemap>();
    InGame.instance.globalGradients.backgroundFarTilemap = grid.transform.Find("Background Far").GetComponent<Tilemap>();
    InGame.instance.globalGradients.backgroundMiddleTilemap = grid.transform.Find("Background Middle").GetComponent<Tilemap>();
    InGame.instance.globalGradients.backgroundCloseTilemap = grid.transform.Find("Background Close").GetComponent<Tilemap>();
    InGame.instance.globalGradients.fortressBackTilemap = grid.transform.Find("Fortress - Back").GetComponent<Tilemap>();
    InGame.instance.globalGradients.foregroundTilemap = grid.transform.Find("Foreground").GetComponent<Tilemap>();
    InGame.instance.globalGradients.fortressFrontTilemap = grid.transform.Find("Fortress - Front").GetComponent<Tilemap>();
    InGame.instance.globalGradients.wallsTilemap = grid.transform.Find("Walls").GetComponent<Tilemap>();
    InGame.instance.globalGradients.floorsTilemap = grid.transform.Find("Floors").GetComponent<Tilemap>();
    InGame.instance.globalGradients.blendsTilemap = grid.transform.Find("Blends").GetComponent<Tilemap>();
    InGame.instance.globalGradients.detailTilemap = grid.transform.Find("Detail").GetComponent<Tilemap>();
    InGame.instance.globalGradients.buildingsBackTilemap = grid.transform.Find("Buildings - Back").GetComponent<Tilemap>();
    InGame.instance.globalGradients.buildingsFrontTilemap = grid.transform.Find("Buildings - Front").GetComponent<Tilemap>();
    InGame.instance.globalGradients.overlay1Tilemap = grid.transform.Find("Overlay1").GetComponent<Tilemap>();
    InGame.instance.globalGradients.overlay2Tilemap = grid.transform.Find("Overlay2").GetComponent<Tilemap>();

    InGame.instance.globalGradients.canUpdateGradients = true;
  }

  void Start() {
    if (FindObjectsByType<InGame>(FindObjectsInactive.Include).Length == 0) {
      Instantiate(Helpers.GetOrException(Objects.prefabs, "in-game"), Vector2.zero, Quaternion.identity);
    } else {
      AssignTilemaps();
    }

    anim = GetComponent<Animator>();
    areaImage = gameObject.transform.Find("AreaImage").GetComponent<Image>();
  }

  public void RepaintGradient() {
    InGame.instance.globalGradients.area = GameData.area;

    if (Helpers.IsValueInArray(Constants.nonGradientAreas, GameData.area)) {
      InGame.instance.globalGradients.ResetTilemaps(); // reset tilemaps to avoid showing colors underground, in hellscape, or skyway
    }
  }

  public void UpdatePlayerPosition() {
    if (DataManager.instance.anchorIndex.Value != -1) {
      GameObject currentAnchor = sceneAnchorers[DataManager.instance.anchorIndex.Value];

      float newHeroX = currentAnchor.transform.position.x;
      float heroY = Hero.instance.isGrounded ? currentAnchor.transform.position.y : Hero.instance.transform.position.y;

      if (Hero.instance.transform.position.x != newHeroX) {
        Hero.instance.transform.position = new Vector2(newHeroX, heroY);
      }
    }

    Hero.instance.gameObject.transform.Find("ProximityCheck").gameObject.SetActive(true);
  }

  public void ClearAnchorIndex() {
    DataManager.instance.anchorIndex = -1;
  }

  void Update() {}

  public void PauseUntilFading() {
    anim.speed = 1;
    InGame.instance.SetPauseCase("fading-in");
  }

  public void PrepareAreaTransition() {
    InGame.instance.StopSoundtrack();
    InGame.instance.ClearPauseTimes();
    anim.speed = 1;
    anim.enabled = true;
    anim.Play("area-transition", -1, normalizedTime: 0);
  }

  public void ChangeArea() {
    PauseUntilFading();
  }

  public void ProceedWhenFading() {
    InGame.instance.ClearPauseCase();
    timeOnFade = Time.realtimeSinceStartup;
  }

  public void OverlayStandBy() {
    anim.speed = 0;
    anim.enabled = false;
  }

  public void NotifyFlashFadeOutFinish() {
    InGame.instance.FlashFinish();
  }

  public void FlashFadeOut() {
    anim.speed = 1;
    anim.enabled = true;
    anim.Play("flash-fade-out");
  }

  public void FlashFadeIn() {
    anim.Play("flash-fade-in");
  }

  public void FinishFlashFadeIn() {
    // forces an opacity of 0 into the overlay's image in case this function runs before the animation finishes
    areaImage.color = new Color(areaImage.color.r, areaImage.color.g, areaImage.color.b, 0f);

    anim.speed = 0;
    anim.enabled = false;
    Hero.instance.PerformFlipAfterPortalTransition();
  }

  public void PlaySoundtrack() {
    InGame.instance.PlaySoundtrack(GameData.area);
  }
}
