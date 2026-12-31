using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Hero : MonoBehaviour {
  [NonSerialized] public bool showDebug = false;

  [NonSerialized] public string pauseCase = "intro";
  [SerializeField] public List<Consumable> consumables = new List<Consumable>();
  [SerializeField] public float speed = 5;
  [SerializeField] public string groundType = "level";

  private const float maxAirHurtHorizontalVelocity = 8.5f; // caps airborne hurt knockback to avoid trapping the Hero in wall geometry

  // to hold onto the ground type value should an action modify it
  [SerializeField] public string tempGroundType = "";

  [Header("Movement Specific Properties")]
    [SerializeField] public float jumpHeight = GameData.playerJumpHeight;
    [SerializeField] public float moveFriction = GameData.playerMovementFriction;
    [SerializeField] public float moveSpeed = GameData.playerMovementSpeed;
    [SerializeField] public string groundMaterial = "";
  [Space(10)]

  [SerializeField] private float jetpackHeight;

  [SerializeField] public GameObject mpBarContainer;
  [SerializeField] public GameObject weaponCollider;
  [SerializeField] public GameObject shieldCollider;
  [SerializeField] public GameObject bow;
  [SerializeField] public GameObject airEdgeCheck;
  [SerializeField] public GameObject undergroundLight;
  [SerializeField] public GameObject indicator;
  public AirEdgeCheck airEdgeCheckScript;
  public ProximityCheck proximityCheckScript;
  public ProjectileCheck projectileCheckScript;

  public BoxCollider2D heroCollider;
  private BoxCollider2D directionCheckFrontCollider;
  private BoxCollider2D directionCheckBottomCollider;
  public Rigidbody2D body;
  private CollisionDetectionMode2D defaultCollisionDetectionMode; // preserves the configured mode while knockback uses continuous collision detection
  public Animator anim;
  private SpriteRenderer heroRenderer;
  private AudioSource audioSource;
  private static readonly int heroLightCutoutEnabledId = Shader.PropertyToID("_HeroLightCutoutEnabled");
  private static readonly int heroLightWorldCenterId = Shader.PropertyToID("_HeroLightWorldCenter");
  private static readonly int heroLightWorldAxisXId = Shader.PropertyToID("_HeroLightWorldAxisX");
  private static readonly int heroLightWorldAxisYId = Shader.PropertyToID("_HeroLightWorldAxisY");

  public float heroHeight;
  public float heroWidth;

  public bool collidingTop = false;
  public bool collidingBottom = false;
  public bool collidingFront = false;
  public bool collidingBack = false;

  // for when player must move on their own
  public bool isAutonomous = false;
  public bool mustTransitionOnAir = false;

  public bool isRunning;
  public bool isGrounded;
  public bool canFlipOnAir;
  public bool isFalling;
  public bool isJumping;

  public bool canDoubleJump = false;

  public int jumpsExecuted = 0;

  public bool canCastMagic = false;
  public bool hasLightUnderground = false;
  public int isHurt = 0;

  public bool isShocked = false;
  public bool isSlammed = false;
  public bool isFallingSlammed = false;
  public bool isRecoveringFromSlam = false;
  public bool isFrozen = false;
  public int isDead = 0;

  public bool isDefending = false;
  public bool isParrying = false;
  public bool isClashing = false;
  public bool isFacingLeft;

  public bool isAttackingSingle;
  public bool isAttackingHeavy;

  public bool isAirAttackSingle;
  public bool isAirAttackHeavy;

  // should set to true once the player learns to kick
  public bool canKick = false;
  public bool isKicking;

  // should set to true once the player learns to drop kick
  public bool canDropKick = false;
  public bool isDropKicking;

  public bool isPunching;
  public bool isAirPunching;

  // isThrowing determines a throw in an int, so it's 0 when not throwing, but 1 or 2 depending on what arm throws
  public int isThrowing;

  public bool isShootingPull;

  public bool isInvulnerable = false;

  public bool isOnChat = false;

  public bool isReading = false;

  public float damageStartTime = 0;

  // TODO: develop a logic to ensure this time can be influenced by level, i.e. the higher the level, the higher the recover time (the longer invulnerability lasts)
  public float damageRecoverTime = 3000f;

  public bool horizontalCollision;

  public Vector2 heroDimensions = new Vector2(1.136886f, 2.290915f);

  public float horizontalInput = 0;
  public float verticalInput = 0;
  public int armUsed = 0;

  public int direction = 1;

  public GameObject nearbyInteractableObject;
  public GameObject NPCnearby;
  public string NPCnearbyAction;
  [SerializeField] public string collisionDirection = "";
  [SerializeField] public string blockedDirection = "";
  [SerializeField] public string flipToPosition = "";
  public bool hurtFromBehind = false;
  public bool isCollidingWithCeiling = false;

  public bool isIndoors = false;

  // PLAYER STATS
    [NonSerialized] public int playerLevel = 1;
    [NonSerialized] public int currentHP = GameData.baseHP;
    [NonSerialized] public int maxHP = GameData.baseHP;
    [NonSerialized] public int currentMP = GameData.baseHP;
    [NonSerialized] public int maxMP = GameData.baseHP;
    [NonSerialized] public List<string> statuses = new ();
    [NonSerialized] public int exp = 0;
    [NonSerialized] public int next = 0;
    [NonSerialized] public int gold = 20000;
    [NonSerialized] public int strength = GameData.baseSTR;
    [NonSerialized] public int stamina = GameData.baseSTA;
    [NonSerialized] public float luckPercentage = GameData.baseLCK;
    [NonSerialized] public float criticalPercentage = GameData.baseCRI;
    [NonSerialized] public string location = "meadows";
    [NonSerialized] public HeroMagicResistance[] magicResistances = new HeroMagicResistance[] {
      new HeroMagicResistance() {name = "earth", frequency = 0},
      new HeroMagicResistance() {name = "air", frequency = 0},
      new HeroMagicResistance() {name = "water", frequency = 0},
      new HeroMagicResistance() {name = "fire", frequency = 0},
      new HeroMagicResistance() {name = "lightning", frequency = 0},
      new HeroMagicResistance() {name = "ice", frequency = 0},
      new HeroMagicResistance() {name = "light", frequency = 0},
      new HeroMagicResistance() {name = "dark", frequency = 0}
    };

    [NonSerialized] public HeroMagicResistance[] effectMagicResistances = new HeroMagicResistance[] {
      new HeroMagicResistance() {name = "earth", frequency = 0},
      new HeroMagicResistance() {name = "air", frequency = 0},
      new HeroMagicResistance() {name = "water", frequency = 0},
      new HeroMagicResistance() {name = "fire", frequency = 0},
      new HeroMagicResistance() {name = "lightning", frequency = 0},
      new HeroMagicResistance() {name = "ice", frequency = 0},
      new HeroMagicResistance() {name = "light", frequency = 0},
      new HeroMagicResistance() {name = "dark", frequency = 0}
    };

    [NonSerialized] public Dictionary<string, int> magicResistanceTypeIndex = new() {
      {"Earth", 0},
      {"Air", 1},
      {"Water", 2},
      {"Fire", 3},
      {"Lightning", 4},
      {"Ice", 5},
      {"Light", 6},
      {"Dark", 7},
    };

  // PLAYER EQUIPMENT
    [NonSerialized] public static string bodyEquipment = "body-1";
    [NonSerialized] public static string arm1Equipment = "basic-longsword";
    [NonSerialized] public static string arm2Equipment = "basic-longsword";
    [NonSerialized] public static string neckEquipment = "";
    [NonSerialized] public static string armwear1Equipment = "";
    [NonSerialized] public static string armwear2Equipment = "";
    [NonSerialized] public static string ring1Equipment = "";
    [NonSerialized] public static string ring2Equipment = "";

    [NonSerialized] public static string projectileEquipment = "";

    [NonSerialized] public string[] equipmentArray = { bodyEquipment, arm1Equipment, arm2Equipment, neckEquipment, armwear1Equipment, armwear2Equipment, ring1Equipment, ring2Equipment};
    // this one should correspond with the shop categories
    [NonSerialized] public string[][] shopComparisonArray = {
      new string[] {arm1Equipment, arm2Equipment},
      new string[] {arm1Equipment, arm2Equipment},
      new string[] {neckEquipment},
      new string[] {armwear1Equipment, armwear2Equipment},
      new string[] {ring1Equipment, ring2Equipment},
      new string[] {},
      new string[] {},
      new string[] {}
    };

  // PLAYER EQUIPPED STATS
    [NonSerialized] public float equippedSTR = 0f;
    [NonSerialized] public float equippedSTA = 0f;
    [NonSerialized] public float equippedLUCK = 0f;
    [NonSerialized] public float equippedCRIT = 0f;
    [NonSerialized] public static int equippedATK1 = 0;
    [NonSerialized] public static int equippedATK2 = 0;
    [NonSerialized] public int equippedDEF1 = 0;
    [NonSerialized] public int equippedDEF2 = 0;


    [SerializeField] public List<string> infusedMagics = new ();


  // PLAYER EFFECT STATS
    [SerializeField] public float effectSTR = 0f;
    [SerializeField] public float effectSTA = 0f;
    [SerializeField] public float effectCRIT = 0f;
    [SerializeField] public float effectLCK = 0f;
    [SerializeField] public float effectSpeed = 0f;
    [SerializeField] public float effectJump = 0f;
    [SerializeField] public int effectStamina = 1;
    [SerializeField] public int effectStrength = 1;
    [SerializeField] public int effectShock = 0;
    [SerializeField] public int effectFrozen = 0;
    [SerializeField] public int effectSealed = 0;
    [SerializeField] public int effectPoisoned = 0;
    // TODO: consider if poisonType is needed at all
    [SerializeField] public string poisonType = "";
    [SerializeField] public int poisonDamage = 0;

  [NonSerialized] public float poisonAttackInterval = 900;
  [NonSerialized] public float poisonEffectDuration = 450;
  [NonSerialized] public float poisonEffectTime = 0;
  [NonSerialized] public float poisonTime = 0;
  [NonSerialized] public int poisonAttackCounter = 1;

  private int lastSign = 0;

  // TODO: consider which const variables like this could be moved to Constants.cs
  private const float groundSupportGracePeriod = 0.1f;
  private const float wallBumpRecoilDuration = 0.15f;
  private const float speedBoostWallBumpDistanceMultiplier = 1.5f;
  private const float slamWallSeparationPixels = 2f;
  private float groundSupportLostAt = -1f;
  private float wallBumpRecoilRemaining = 0f;
  private float wallBumpRecoilVelocity = 0f;
  private readonly HashSet<Collider2D> landingSupportContacts = new HashSet<Collider2D>();
  private readonly HashSet<Collider2D> bottomGroundContacts = new HashSet<Collider2D>();
  private readonly HashSet<Collider2D> ceilingContacts = new HashSet<Collider2D>();
  private readonly HashSet<Collider2D> frontBlockingContacts = new HashSet<Collider2D>();
  private readonly HashSet<Collider2D> backBlockingContacts = new HashSet<Collider2D>();
    private bool tempGroundTypeIsAirborneCache;
  public IceEffect currentIceEffect;
  private GameObject currentIceCrack;
  [NonSerialized] public List<Item> items = new List<Item>();
  [NonSerialized] public List<Item> relicItems = new List<Item>();

  public float tiredPercentageThreshold = 0.2f;

  private int maxShieldHP = 0;
  private float currentShieldHP = 0;
  private float currentShieldRecoverTime = 0;
  private float shieldDropTime = 0;

  // TODO: remove these variables and add a new dictionary when adding another shield sprite
  public int dummyShieldHP = 5;
  public float dummyShieldRecoverTime = 2000;

  private Vector2 transportLocation;

  public bool isPaused;

  [NonSerialized] public GameObject currentRoom;

  [NonSerialized] public bool canMap = false;

  [NonSerialized] public int bossTransitionDirection = 0;

  [NonSerialized] private Dictionary<string, string> npcNodes = new() {
    {"meadows-peddler", ""},
    {"peasant-girl", ""}
  };

  public static Hero instance;
  private void Awake() {
    if (instance == null) {
      instance = this;
      DontDestroyOnLoad(gameObject);
    } else if (instance != this) {
      Destroy(gameObject); // Destroy any duplicates! Only ONE hero can exist!
    }
  }

  // called when script is loaded
  private void Start() {
    #if !UNITY_EDITOR
      // sets the player position when not in the editor
      transform.position = new Vector2(GameData.playerX, GameData.playerY);
    #endif

    heroCollider = GetComponent<BoxCollider2D>();
    directionCheckFrontCollider = transform.Find("DirectionCheck-Front").GetComponent<BoxCollider2D>();
    directionCheckBottomCollider = transform.Find("DirectionCheck-Bottom").GetComponent<BoxCollider2D>();
    body = GetComponent<Rigidbody2D>();
    defaultCollisionDetectionMode = body.collisionDetectionMode; // restores the scene's collision mode after hurt recovery
    anim = GetComponent<Animator>();
    heroRenderer = GetComponent<SpriteRenderer>();
    audioSource = GetComponent<AudioSource>();
    airEdgeCheckScript = airEdgeCheck.GetComponent<AirEdgeCheck>();
    proximityCheckScript = transform.Find("ProximityCheck").GetComponent<ProximityCheck>();
    projectileCheckScript = transform.Find("ProjectileCheck").GetComponent<ProjectileCheck>();
    // currentWeapon = weapons[weaponIndex % weapons.Length];

    heroHeight = heroRenderer.bounds.size.y;
    heroWidth = heroRenderer.bounds.size.x;

    // TODO: move this to shield equipment change once equipment options are available
    maxShieldHP = dummyShieldHP;
    currentShieldHP = maxShieldHP;
    currentShieldRecoverTime = dummyShieldRecoverTime;

    //test items and equipment
    #if UNITY_EDITOR
      items.Add(new Item("cheese-wheel", 10));
      items.Add(new Item("watermelon", 10));
      items.Add(new Item("honeydew", 10));
      items.Add(new Item("coconut", 10));
      items.Add(new Item("luck-flask", 1));
      items.Add(new Item("random-flask", 5));
      items.Add(new Item("strength-flask", 1));
      items.Add(new Item("stamina-flask", 5));
      items.Add(new Item("magic-vial", 1));
      items.Add(new Item("potion", 1));
      items.Add(new Item("chicken-drumstick", 5));
      items.Add(new Item("basic-shield", 2));
      items.Add(new Item("basic-sword", 1));
      items.Add(new Item("basic-longsword", 1));
      items.Add(new Item("love-necklace", 1));
      // items.Add(new Item("solomon-ring", 1));
      items.Add(new Item("ra-ring", 1));
      items.Add(new Item("skull-ring", 1));
      items.Add(new Item("gold-bracelet", 1));
      items.Add(new Item("silver-bracelet", 1));
      items.Add(new Item("rabbit-paw", 1));
      items.Add(new Item("moonlight-pendant", 1));
      items.Add(new Item("rainbow-bracer", 1));
      items.Add(new Item("body-1", 1));
      items.Add(new Item("lance", 30));
      items.Add(new Item("axe", 20));
      items.Add(new Item("hatchet", 14));
      items.Add(new Item("shuriken-6", 23));
      items.Add(new Item("shuriken-4", 50));
      items.Add(new Item("dagger", 30));
      items.Add(new Item("kunai", 37));
      items.Add(new Item("basic-bow", 1));
      items.Add(new Item("arrow-standard", 21));
      items.Add(new Item("arrow-poison", 50));
      items.Add(new Item("arrow-fire", 50));
      items.Add(new Item("bomb", 99));
      items.Add(new Item("skeleton-king-giant-bone", 16));
      items.Add(new Item("elixir", 99));
      items.Add(new Item("theriac", 1));
      items.Add(new Item("skull", 1));
      items.Add(new Item("textiles", 1));
      items.Add(new Item("amethyst", 1));
      items.Add(new Item("ruby", 1));
      items.Add(new Item("citrine", 1));
      items.Add(new Item("emerald", 1));
      items.Add(new Item("critical-flask", 1));
      items.Add(new Item("hashish", 1));
      items.Add(new Item("pearl", 1));
      items.Add(new Item("mid-potion", 1));
      // items.Add(new Item("high-potion", 1));
      items.Add(new Item("air-med", 5));
      items.Add(new Item("dark-med", 5));
      items.Add(new Item("earth-med", 5));
      items.Add(new Item("fire-med", 5));
      items.Add(new Item("ice-med", 5));
      items.Add(new Item("light-med", 5));
      items.Add(new Item("lightning-med", 5));
      items.Add(new Item("water-med", 5));
      items.Add(new Item("watermelon-slice", 1));
      items.Add(new Item("arrow-ice", 100));
      items.Add(new Item("speed-potion", 10));

      bodyEquipment = "body-1";
      canKick = true;
      canDropKick = true;

      // TODO: use this code to navigate while underwater
      // anim.speed = 0.66f;
      // jumpHeight = 10;

      items.Add(new Item("apple", 3));
      items.Add(new Item("strawberry", 8));
      items.Add(new Item("banana", 2));
      items.Add(new Item("pineapple", 1));
      items.Add(new Item("mango", 2));

      items.Add(new Item("air-infusion", 5));
      items.Add(new Item("dark-infusion", 5));
      items.Add(new Item("earth-infusion", 5));
      items.Add(new Item("fire-infusion", 5));
      items.Add(new Item("ice-infusion", 5));
      items.Add(new Item("light-infusion", 5));
      items.Add(new Item("lightning-infusion", 5));
      items.Add(new Item("water-infusion", 5));
      items.Add(new Item("leprechaun-mushroom", 10));

    #else
      items.Add(new Item("arrow-fire", 25));
      items.Add(new Item("arrow-poison", 25));
      items.Add(new Item("arrow-standard", 25));
      items.Add(new Item("random-flask", 5));
      items.Add(new Item("axe", 25));
      items.Add(new Item("basic-shield", 1));
      items.Add(new Item("basic-sword", 1));
      items.Add(new Item("body-1", 1));
      items.Add(new Item("bomb", 25));
      items.Add(new Item("basic-bow", 1));
      items.Add(new Item("chicken-drumstick", 2));
      items.Add(new Item("hatchet", 25));
      items.Add(new Item("skeleton-king-giant-bone", 25));
      items.Add(new Item("dagger", 25));
      items.Add(new Item("kunai", 25));
      items.Add(new Item("lance", 25));
      items.Add(new Item("potion", 25));
      items.Add(new Item("shuriken-4", 25));
      items.Add(new Item("shuriken-6", 25));
      items.Add(new Item("watermelon", 10));
      items.Add(new Item("honeydew", 10));
      items.Add(new Item("coconut", 10));
      items.Add(new Item("arrow-ice", 10));

      items.Add(new Item("darklord-sword", 1));
    #endif

    // TODO: after implementing the load functionality, playerLevel should be updated via reading save data
    SetupStatsByLevel();
  }

  public void AddToRelics(string relicKey) {
    // failsafe to not get an already owned relic twice. This bool shouldn't even have to ever be true if already owned relics get destroyed on area entry
    bool hasRelicAlready = relicItems.Any(currRelic => currRelic.key == relicKey);

    if (!hasRelicAlready) {
      // For the first time, the pause buttons must be changed to allow for the Relic button to be enabled
      if (relicItems.Count == 0) {
        // fetch all buttons involved
        Transform mainCanvas = InGame.instance.pauseCanvas.transform.Find("PauseBackground").Find("Wrapper Outline").Find("Right Outline").Find("MainCanvas");
        GameObject buttonEquipment = mainCanvas.Find("ButtonEquipment").gameObject;
        GameObject buttonRelics = mainCanvas.Find("ButtonRelics").gameObject;
        GameObject buttonMap = mainCanvas.Find("ButtonMap").gameObject;

        // modify button navigation targets
        Navigation newButtonEquipmentNavigation = new Navigation();
        newButtonEquipmentNavigation.mode = Navigation.Mode.Explicit;
        newButtonEquipmentNavigation.selectOnDown = buttonRelics.GetComponent<Button>();
        newButtonEquipmentNavigation.selectOnUp = mainCanvas.Find("ButtonItems").GetComponent<Button>();
        buttonEquipment.GetComponent<Button>().navigation = newButtonEquipmentNavigation;

        Navigation newButtonMapNavigation = new Navigation();
        newButtonMapNavigation.mode = Navigation.Mode.Explicit;
        newButtonMapNavigation.selectOnDown = mainCanvas.Find("ButtonOptions").GetComponent<Button>();
        newButtonMapNavigation.selectOnUp = buttonRelics.GetComponent<Button>();
        buttonMap.GetComponent<Button>().navigation = newButtonMapNavigation;

        // modify button text opacity
        buttonRelics.transform.Find("Text").GetComponent<Text>().color = new Color(1f, 1f, 1f, 1f);
      }

      relicItems.Add(new Item(relicKey, 1));

      // TODO: though this sets a hero property given the relic effect value (a string), it's necessary to create a switch block to determine how
      // this should happen given the effect type as well
      RelicEffect newRelicEffect = Helpers.GetOrException(Objects.relicItems, relicKey).effect;

      if (newRelicEffect != null) {
        this.GetType().GetField(newRelicEffect.value).SetValue(this, true);
      }

      // modifies the area depending on if the relic involves light
      if (relicKey == "royal-lamp") {
        undergroundLight.SetActive(true);
      } else if (relicKey == "dawn-gem") {
        undergroundLight.SetActive(true);
        undergroundLight.transform.localScale = new Vector2(6, 6);
      } else if (relicKey == "sundrop") {
        DisableUndergroundLighting();
      }
    }
  }

  public void SetupStatsByLevel() {
    foreach (string currStat in GameData.playerStats) {
      switch(currStat) {
        case "HP":
          int hpByLevel = (int)Helpers.GetStatByLevel(currStat, playerLevel);
          // only modify max value (avoids full recovery after level up)
          maxHP = hpByLevel;
        break;
        case "MP":
          int mpByLevel = (int)Helpers.GetStatByLevel(currStat, playerLevel);
          // only modify max value (avoids full recovery after level up)
          maxMP = mpByLevel;
        break;
        case "STR":
          strength = (int)Helpers.GetStatByLevel(currStat, playerLevel);
        break;
        case "STA":
          stamina = (int)Helpers.GetStatByLevel(currStat, playerLevel);
        break;
        case "CRI":
          criticalPercentage = Helpers.GetStatByLevel(currStat, playerLevel);
        break;
        case "LCK":
          luckPercentage = Helpers.GetStatByLevel(currStat, playerLevel);
        break;
      }
    }

    UpdateStatsValues();

    next = Helpers.NextLevelEXP(playerLevel + 1);
  }

  public float GetGroundVerticalModifier(string groundType, float currentSpeed) {
    if (!isGrounded) {
      return body.linearVelocity.y;
    }

    if (groundType == "level") {
      return 0;
    }

    // inclines rise to the right; descents rise to the left. Use horizontal speed to preserve that ratio.
    if (groundType == "incline") {
      return currentSpeed * Constants.inclineSlope;
    } else if (groundType == "descent") {
      return -currentSpeed * Constants.inclineSlope;
    }

    return 0;
  }

  public void RemoveStatusEffects(string statusHeal) {
    // start from last to first to safely remove as we check each consumable
    for (int i = consumables.Count - 1; i >= 0; i--) {
      Consumable currentConsumable = consumables[i];

      // only work with consumables which are magic damage effects
      if (!Helpers.IsValueInArray(Constants.magicDamageEffects, currentConsumable.key)) continue;

      bool shouldRemove = statusHeal == "all" || currentConsumable.key.StartsWith($"{statusHeal}-");

      if (shouldRemove) {
        UpdateEffectValues(currentConsumable.key, false);
        consumables.RemoveAt(i);
        infusedMagics.Remove(currentConsumable.key.Split('-')[0]);
      }
    }

    UpdateEffectMagicResistances();
    InGame.instance.UpdateEffectWheel();
  }

  // adds consumable if it hasn't been consumed before, but
  // update the consumable's use time if it has been consumed before
  public void AddConsumable(Consumable newConsumable) {
    // TODO: consider if a flag should be created to understand if the consumable is a magic damage effect (i.e. second element is a number)
    bool isInfusion = newConsumable.key.Contains("infusion");

    string[] consumableGroup = newConsumable.key.Split('-');
    string consumableKey = isInfusion ? newConsumable.key : consumableGroup[0];
    int consumableLevel = consumableGroup.Length > 1 && int.TryParse(consumableGroup[1], out _) ? int.Parse(consumableGroup[1]) : 0;

    Consumable existingConsumable = consumables.FirstOrDefault(c => c.key.Split('-')[0] == consumableKey);

    if (existingConsumable == null) { // add consumable if it doesn't currently exist (i.e. not consumed)
      consumables.Add(newConsumable);

      if (isInfusion) {
        InGame.instance.PlaySound(Helpers.GetOrException(Sounds.elementEquipSounds, consumableGroup[0]), transform.position);
        // TODO: consider adding a pulse effect
        infusedMagics.Add(consumableGroup[0]);
      }

      UpdateEffectValues(newConsumable.key, true);
      UpdateEffectMagicResistances();
      InGame.instance.UpdateEffectWheel();
    } else { // update the existing consumable's time if it does exist
      existingConsumable.useTime = newConsumable.useTime;

      // if the existing consumable is a magical damage (e.g. "<element>-<number>", then check if its level is smaller. If so, update with incoming values)
      string[] existingGroup = existingConsumable.key.Split('-');
      if (existingGroup.Length > 1 && int.TryParse(existingGroup[1], out _) && consumableLevel > int.Parse(existingGroup[1])) {
        existingConsumable.key = newConsumable.key;
        existingConsumable.duration = newConsumable.duration;
      }
    }
  }

  public int GetPoisonDamage(string damageKey) {
    int damageLevel = int.Parse(damageKey.Split('-')[1]);

    // damage 5% (or closest multiple of 5) on level 2
    if (damageLevel == 2) return (int)(Mathf.Floor((maxHP * 0.05f) / 5f) * 5f);

    // damage 10% (or closest multiple of 5) on level 3
    if (damageLevel == 3) return (int)(Mathf.Floor((maxHP * 0.1f) / 5f) * 5f);

    // level 1 simply damages as little as possible
    return Constants.minimumDamageDealt;
  }

  public void UpdateEffectValues(string key, bool add) {
    RegularItem effectItem = Helpers.GetOrException(Objects.regularItems, key);
    int multiplier = add ? 1 : -1;

    effectSTR += (float)(effectItem.effects.atk ?? 0) * multiplier;
    effectSTA += (float)(effectItem.effects.def ?? 0) * multiplier;
    effectCRIT += (float)(effectItem.effects.crit ?? 0) * multiplier;
    effectLCK += (float)(effectItem.effects.luck ?? 0) * multiplier;

    effectSpeed += (float)(effectItem.effects.speed ?? 0) * multiplier;
    anim.speed = (1 * (groundMaterial == "" ? 1 : Helpers.GetOrException(Objects.zoneSpecs, groundMaterial).animSpeed))  * (1 + (effectSpeed / 10));

    effectJump += (float)(effectItem.effects.jumpHeight ?? 0) * multiplier;
    jumpHeight = (groundMaterial == "" ? GameData.playerJumpHeight : Helpers.GetOrException(Objects.zoneSpecs, groundMaterial).jumpHeight) * (1 + (effectJump / 10));

    effectStamina += (effectItem.effects.stamina ?? 0) * multiplier;
    effectStrength += (effectItem.effects.strength ?? 0) * multiplier;
    effectShock += (effectItem.effects.shock ?? 0) * multiplier;
    effectFrozen += (effectItem.effects.iceStrength ?? 0) * multiplier;
    effectSealed += (effectItem.effects.seal ?? 0) * multiplier;

    effectPoisoned += (effectItem.effects.poison ?? 0) * multiplier;
    poisonTime = add ? Time.time * 1000 : 0;
    poisonType = add ? key : "";
    poisonDamage = add && key.Contains("dark") && !key.Contains("infusion") ? GetPoisonDamage(key) : 0;

    // reset the poison counter to allow for subsequent dark damages to occur
    // (since the timed damage depends on the counter's value)
    poisonAttackCounter = 1;

    string statusEffect = effectItem.effects.status;

    if (statusEffect != null) {
      if (add) {
        statuses.Add(statusEffect);
      } else {
        statuses.Remove(statusEffect);
      }
      InGame.instance.UpdatePauseEffects();
    }
  }

  public void UpdateStatsValues() {
    equippedSTR = PrepareEquippedStat("atk");
    equippedSTA = PrepareEquippedStat("def");
    equippedLUCK = PrepareEquippedStat("luck");
    equippedCRIT = PrepareEquippedStat("crit");

    equippedATK1 = (arm1Equipment != "" ? Helpers.GetOrException(Objects.regularItems, arm1Equipment).effects.atk != null ? (int)Helpers.GetOrException(Objects.regularItems, arm1Equipment).effects.atk : 0 : 0) + (projectileEquipment != "" ? Helpers.GetOrException(Objects.regularItems, projectileEquipment).effects.atk ?? 0 : 0);
    equippedATK2 = (arm2Equipment != "" ? Helpers.GetOrException(Objects.regularItems, arm2Equipment).effects.atk != null ? (int)Helpers.GetOrException(Objects.regularItems, arm2Equipment).effects.atk : 0 : 0)  + (projectileEquipment != "" ? Helpers.GetOrException(Objects.regularItems, projectileEquipment).effects.atk ?? 0 : 0);
    equippedDEF1 = arm1Equipment != "" ? Helpers.GetOrException(Objects.regularItems, arm1Equipment).effects.def != null ? (int)Helpers.GetOrException(Objects.regularItems, arm1Equipment).effects.def : 0 : 0;
    equippedDEF2 = arm2Equipment != "" ? Helpers.GetOrException(Objects.regularItems, arm2Equipment).effects.def != null ? (int)Helpers.GetOrException(Objects.regularItems, arm2Equipment).effects.def : 0 : 0;

    equippedSTR = equippedSTR - (arm1Equipment == "" ? 0 : equippedATK1) - (arm2Equipment == "" ? 0 : equippedATK2) + (projectileEquipment != "" ? Helpers.GetOrException(Objects.regularItems, projectileEquipment).effects.atk * 2 ?? 0 : 0);
    equippedSTA = equippedSTA - (arm1Equipment == "" ? 0 : equippedDEF1) - (arm2Equipment == "" ? 0 : equippedDEF2) + (projectileEquipment != "" ? Helpers.GetOrException(Objects.regularItems, projectileEquipment).effects.atk * 2 ?? 0 : 0);

    UpdateMagicResistances();
  }

  public float PrepareEquippedStat(string effect) {
    float totalStat = 0.0f;

    int i = 0;
    foreach (string currentEquipment in equipmentArray) {
      if (currentEquipment != "") {
        Effects currentEffects = Helpers.GetOrException(Objects.regularItems, currentEquipment).effects;
        if (currentEffects.GetType().GetField(effect).GetValue(currentEffects) != null) {
          totalStat += float.Parse(currentEffects.GetType().GetField(effect).GetValue(currentEffects).ToString());
        }
      }

      i++;
    }

    return totalStat;
  }

  public void UpdateMagicResistances() {
    foreach (HeroMagicResistance currHeroMR in magicResistances) {
      // Frequencies are implied to be decided by item equipped only
      currHeroMR.frequency = 0;
    }

    foreach (string currentEquipment in equipmentArray) {
      if (currentEquipment != "") {
        RegularItem currentRegularItem = Helpers.GetOrException(Objects.regularItems, currentEquipment);

        if (currentRegularItem.effects.magicResistances != null) {
          foreach (MagicResistance currMagicResistance in currentRegularItem.effects.magicResistances) {
            magicResistances[Helpers.GetOrException(magicResistanceTypeIndex, currMagicResistance.name)].frequency += currMagicResistance.type == "add" ? 1 : -1;
          }
        }
      }
    }
  }

  public void UpdateEffectMagicResistances() {
    foreach (HeroMagicResistance currentEffectHeroMR in effectMagicResistances) {
      currentEffectHeroMR.frequency = 0;
    }

    foreach (Consumable currentConsumable in consumables) {
      RegularItem currentRegularItem = Helpers.GetOrException(Objects.regularItems, currentConsumable.key);

      if (currentRegularItem.effects.magicResistances != null) {
        foreach (MagicResistance currMagicResistance in currentRegularItem.effects.magicResistances) {
          effectMagicResistances[Helpers.GetOrException(magicResistanceTypeIndex, currMagicResistance.name)].frequency += currMagicResistance.type == "add" ? 1 : -1;
        }
      }
    }
  }

  public void EquipItem(string newItem, int itemIndex) {
    string newItemType = Helpers.GetOrException(Objects.regularItems, newItem).type;
    switch (itemIndex) {
      case 0:
        bodyEquipment = newItem;
      break;
      case 1:
        arm1Equipment = newItem;

        if (Helpers.IsValueInArray(Constants.doubleHandedWeaponTypes, newItemType)) {
          arm2Equipment = newItem;
        } else {
          if (arm2Equipment != "") {
            string arm2Type = Helpers.GetOrException(Objects.regularItems, arm2Equipment).type;

            if (Helpers.IsValueInArray(Constants.doubleHandedWeaponTypes, arm2Type)) {
              arm2Equipment = "";
            }
          }
        }
      break;
      case 2:
        arm2Equipment = newItem;

        if (Helpers.IsValueInArray(Constants.doubleHandedWeaponTypes, newItemType)) {
          arm1Equipment = newItem;
        } else {
          if (arm1Equipment != "") {
            string arm1Type = Helpers.GetOrException(Objects.regularItems, arm1Equipment).type;

            if (Helpers.IsValueInArray(Constants.doubleHandedWeaponTypes, arm1Type)) {
              arm1Equipment = "";
            }
          }
        }
      break;
      case 3:
        neckEquipment = newItem;
      break;
      case 4:
        armwear1Equipment = newItem;
      break;
      case 5:
        armwear2Equipment = newItem;
      break;
      case 6:
        ring1Equipment = newItem;
      break;
      case 7:
        ring2Equipment = newItem;
      break;
      default:
        Debug.Log("Updating item " + newItem + " at index " + itemIndex + " somehow");
      break;
    }

    equipmentArray = new string[] { bodyEquipment, arm1Equipment, arm2Equipment, neckEquipment, armwear1Equipment, armwear2Equipment, ring1Equipment, ring2Equipment};
    UpdateStatsValues();
  }

  public void Unequip(int itemIndex) {
    switch (itemIndex) {
      case 1: {
        string removedItemType = Helpers.GetOrException(Objects.regularItems, arm1Equipment).type;

        if (Helpers.IsValueInArray(Constants.doubleHandedWeaponTypes, removedItemType)) {
          arm2Equipment = "";
        }
        arm1Equipment = "";

        break;
      }
      case 2: {
        string removedItemType = Helpers.GetOrException(Objects.regularItems, arm2Equipment).type;

        if (Helpers.IsValueInArray(Constants.doubleHandedWeaponTypes, removedItemType)) {
          arm1Equipment = "";
        }
        arm2Equipment = "";

        break;
      }
      case 3:
        neckEquipment = "";
      break;
      case 4:
        armwear1Equipment = "";
      break;
      case 5:
        armwear2Equipment = "";
      break;
      case 6:
        ring1Equipment = "";
      break;
      case 7:
        ring2Equipment = "";
      break;
      default:
        Debug.Log("Unequipping item at index " + itemIndex + " somehow");
      break;
    }

    equipmentArray = new string[] { bodyEquipment, arm1Equipment, arm2Equipment, neckEquipment, armwear1Equipment, armwear2Equipment, ring1Equipment, ring2Equipment};
    UpdateStatsValues();
  }

  public int AddAggregate(int aggregate, int currentStat, int maxStat) {
    int modifyingStat = currentStat;

    // if aggregate is negative
    if (aggregate < 0) {
      modifyingStat += aggregate;
      modifyingStat = modifyingStat <= 0 ? Constants.minimumHPorMP : modifyingStat;
    } else {
      // condition below prevents healing more than allowed
      if ((modifyingStat + aggregate) >= maxStat) {
        modifyingStat = maxStat;
      } else {
        modifyingStat += aggregate;
      }
    }

    return modifyingStat;
  }

  public void UpdateStats(string stat, int? aggregate) {
    switch (stat) {
      case "hp":
        currentHP = AddAggregate(aggregate ?? 0, currentHP, maxHP);
      break;
      case "mp":
        currentMP = AddAggregate(aggregate ?? 0, currentMP, maxMP);
      break;
      default:
        Debug.Log("Value for stat \"" + stat + "\" doesn't correspond to this function. Either overload another or check the type");
      break;
    }

    // TODO: build the others as more items are created!
  }

  public void ConsumeItem(string key) {
    Item item = items.FirstOrDefault(i => i.key == key);

    if (item != null) {
      item.amount--;
    }
  }

  public void RemoveItem(int index) {
    items.RemoveAt(index);
  }

  public void PlaySound(AudioClip sound) {
    if (Settings.playSFX) {
      audioSource.PlayOneShot(sound);
    }
  }

  public void PlayRunningSound() {
    string runningOn = isIndoors ? "tile" :
      groundMaterial != "" ? groundMaterial :
      Helpers.GetOrException(Objects.materialsPerArea, GameData.area);

    AudioClip[] materialClips = Helpers.GetOrException(Sounds.runningSounds, runningOn);
    PlaySound(materialClips[UnityEngine.Random.Range(0, materialClips.Length)]);
  }

  public GameObject GetObjectUnder() {
    Collider2D[] colliders = Physics2D.OverlapBoxAll(transform.position, GetComponent<BoxCollider2D>().size, 0f);

    // get the first one that is not Hero
    foreach (Collider2D collider in colliders) {
      if (collider.gameObject.tag != "Hero") {
        return collider.gameObject;
      }
    }

    return null;
  }

  public void PlayAttackSound() {
    RegularItem equipmentUsed = Helpers.GetOrException(Objects.regularItems, equipmentArray[armUsed]);
    weaponCollider.GetComponent<Weapon>().PlaySound(equipmentUsed.type, equipmentArray[armUsed]);
  }

  public void PunchSound() {
    weaponCollider.GetComponent<Weapon>().PlaySound("punch");
  }

  public void KickSound() {
    weaponCollider.GetComponent<Weapon>().PlaySound("kick");
  }

  public void PlayBowSound() {
    bow.GetComponent<Bow>().PlaySound(projectileEquipment);
  }

  public void PerformGroundFall() {
    string fallingOn = isIndoors ? "tile" :
      groundMaterial != "" ? groundMaterial :
      Helpers.GetOrException(Objects.materialsPerArea, GameData.area);

    PlayFallingSound("character", fallingOn);
  }

  public void PlayFallingSound(string type, string fallingOn) {
    PlaySound(Helpers.GetOrException(Helpers.GetOrException(Sounds.fallingSounds, type), fallingOn));
  }

  public void ToggleAirCheck(bool activate) {
    if (activate) {
      if (!airEdgeCheck.activeSelf) {
        airEdgeCheck.SetActive(true);
      }
    } else {
      if (airEdgeCheck.activeSelf) {
        airEdgeCheck.SetActive(false);
      }
    }
  }

  public void GroundOnIncline() {
    ToggleAirCheck(false);
    isJumping = false;
    isFalling = false;
    jumpsExecuted = 0;
    isGrounded = true;
    groundSupportLostAt = -1f;
    blockedDirection = "";
    PerformGroundFall();
  }

  public bool IsOnIncline() {
    return groundType != "level";
  }

  public void ResetColor() {
    heroRenderer.color = Color.white;
  }

  public void ClearInvulnerability() {
    isInvulnerable = false;
    body.mass = 1;
    // restores color so the flicker won't leave it in weird transparency
    ResetColor();
  }

  public void ResumeGame() {
    InGame.instance.ToggleSoundtrack(isPaused);
    isPaused = !isPaused;
    Helpers.TogglePause(isPaused, InGame.instance.pauseCanvas);
  }

  public void PerformPortalTransport() {
    InGame.instance.actionCanvas.SetActive(false);
    transform.position = transportLocation;
    // TODO: define transport location by means of a list so the order can be sequential
    transportLocation = Vector2.zero;
    InGame.instance.FlashFadeIn();
  }

  public void TransportViaPortal(Vector2 newLocation) {
    transportLocation = newLocation;
    InGame.instance.FlashFadeOut();
  }

  public bool IsMovingUphill() {
    return ((isFacingLeft && groundType == "descent") || (!isFacingLeft && groundType == "incline")) && isRunning && isGrounded;
  }

  public float GetInput(string axis) {
    float axisInput = Input.GetAxis(axis == "x" ? "Horizontal" : "Vertical");
    float gamepadStick = Gamepad.current != null ? (
      axis == "x" ? Gamepad.current.leftStick.ReadValue().x : Gamepad.current.leftStick.ReadValue().y
    ) : 0;
    float gamepadDpad = Gamepad.current != null ? (
      axis == "x" ? Gamepad.current.dpad.x.value : Gamepad.current.dpad.y.value
    ): 0;
    float joystickInput = Joystick.current != null ? (
      axis == "x" ? Joystick.current.stick.x.ReadValue() : Joystick.current.stick.y.ReadValue()
    ) : 0;

    float input = Mathf.Max(Mathf.Abs(axisInput), Mathf.Abs(gamepadStick), Mathf.Abs(gamepadDpad), Mathf.Abs(joystickInput));

    if (input == Mathf.Abs(axisInput)) return axisInput;
    if (input == Mathf.Abs(gamepadStick)) return gamepadStick;
    if (input == Mathf.Abs(gamepadDpad)) return gamepadDpad;
    if (input == Mathf.Abs(joystickInput)) return joystickInput;

    return 0;
  }

  // each horizontal key release decrements the ice strength until it reaches 0 and breaks
  private bool CheckStruggle(float xInput) {
    int sign = 0;

    if (xInput > 0) {
      sign = 1;
    } else if (xInput < 0) {
      sign = -1;
    }

    if (sign == 0) return false;

    if (lastSign == 0) {
      lastSign = sign;
      return false;
    }

    if (sign != lastSign) {
      lastSign = sign;
      return true;
    }

    return false;
  }

  // called on every frame of the game
  private void Update() {
    direction = isFacingLeft ? -1 : 1;
    UpdateHorizontalCollisionState();

    // THE DEBUG OPTIONS BELOW SHOULD IDEALLY BE TESTED INDIVIDUALLY (by commenting out all others when testing one) to avoid over saturating the window with colors

    // DEBUG for VELOCITY: draws the speeds used by the player to attempt to see the direction taken on movement
      Helpers.DrawVelocityRays(body, transform.position);

      // overall speed direction
      Debug.DrawRay(transform.position, body.linearVelocity, Helpers.GetOrException(Colors.raycastColors, "vxy"));
    // END of DEBUG for VELOCITY

    // PLAYER FALLING ALGORITHM: checks for ground support before entering the falling state
      Vector2 playerColliderPosition = new Vector2(transform.position.x, transform.position.y + heroHeight / 2);
      // DEBUG: Enable this rectangle to visualize the full-body fall bounds while debugging.
      // InGame.instance.DrawRectangle(playerColliderPosition, heroDimensions);
      bool hasPhysicalGroundSupport = HasPhysicalGroundSupport();
      bool hasGroundSupport = hasPhysicalGroundSupport || IsGroundedOnNearbyIncline();
      if (hasGroundSupport) {
        groundSupportLostAt = -1f;
      } else if (groundSupportLostAt < 0f) {
        groundSupportLostAt = Time.time;
      }

      bool hasLostGroundLongEnough = groundSupportLostAt >= 0f && Time.time - groundSupportLostAt >= groundSupportGracePeriod;
      if (isHurt == 0 && hasLostGroundLongEnough && !isFalling && !isAttackingHeavy && !isDropKicking && (!isJumping || body.linearVelocity.y < Constants.yAirVelocityThreshold)) {
        Fall();
      }
    // end of PLAYER FALLING ALGORITHM

    // DEBUG FOR TILE: checks for tile name and debugs its position
        // InGame.instance.GetTileName(transform.position);
    // END of DEBUG FOR TILE

    if (!isAutonomous) {
      if (!isPaused && pauseCase == "") {
        horizontalInput = isShocked ? 0 : GetInput("x");
        verticalInput = GetInput("y") * (Gamepad.current != null ? (Gamepad.current.dpad.y.value != 0 ? -1 : 1) : 1);

        if (isFrozen && CheckStruggle(horizontalInput)) {
          currentIceEffect.Damage(1);
        }

        if (shieldDropTime != 0) {
          if (Helpers.ExceedsTime(shieldDropTime, currentShieldRecoverTime)) {
            currentShieldHP = maxShieldHP;
            shieldDropTime = 0;
          }
        }

        // Ignore input toward the wall after a bump; clear the lock when input points away.
        bool isWallBumpInputBlocked =
          (blockedDirection == "left" && horizontalInput < -Constants.inputThreshold) ||
          (blockedDirection == "right" && horizontalInput > Constants.inputThreshold);
        if (isWallBumpInputBlocked) {
          horizontalInput = 0;
        } else if (blockedDirection != "") {
          blockedDirection = "";
        }

        bool isWallBumpRecoilActive = isWallBumpInputBlocked && wallBumpRecoilRemaining > 0f;
        if (isWallBumpRecoilActive) {
          body.linearVelocity = new Vector2(wallBumpRecoilVelocity, body.linearVelocity.y);
          wallBumpRecoilRemaining = Mathf.Max(0f, wallBumpRecoilRemaining - Time.deltaTime);
        } else {
          wallBumpRecoilRemaining = 0f;
        }

        // x axis movement
        if (!isWallBumpRecoilActive && !IsHorizontalMovementBlocked(horizontalInput) && isHurt < 1) {
          if (!isDefending && !isParrying && !isClashing && isThrowing == 0) {
            float xMovement = moveFriction > 0 ? Mathf.Lerp(horizontalInput, (speed + effectSpeed) * moveSpeed * direction, moveFriction) : horizontalInput * (speed + effectSpeed);

            // movement happens on this line
            float horizontalMovement = !isFrozen && !isDropKicking && !isSlammed && !isFallingSlammed && !isRecoveringFromSlam ? xMovement : 0;
            body.linearVelocity = new Vector2(horizontalMovement, GetGroundVerticalModifier(groundType, horizontalMovement));
          }

          // flip player back when moving right
          if (!isFrozen && horizontalInput > 0.01f && (isGrounded || canFlipOnAir) && !isAttackingSingle) {
            transform.localScale = Vector3.one;

            if (!isDropKicking) {
              isFacingLeft = false;
            }
          }
          // flip player when moving left
          else if (!isFrozen && horizontalInput < -0.01f && (isGrounded || canFlipOnAir) && !isAttackingSingle && !isSlammed && !isFallingSlammed) {
            FlipPlayer();

            if (!isDropKicking) {
              isFacingLeft = true;
            }
          }
        }

        if (isClashing) {
          // TODO: modify the 2 to make it a multiplier based on enemy strength (?)
          body.linearVelocity = new Vector2( (isFacingLeft ? 1 : -1) * speed * 2, body.linearVelocity.y);
        }

        if (isHurt == 1) {
          body.linearVelocity = new Vector2(0, body.linearVelocity.y);
        }

        if (verticalInput < -Constants.inputThreshold) { // if DOWN key is being held
          if (UserInput.IsAction(ControlActions.Jump, KeyState.Down)) { // Perform actions if JUMP key is also held
            if (isGrounded) {
              if (!isRunning && !isKicking && canKick) { // KICK
                if (effectShock > 0) {
                  isShocked = true;
                } else {
                  isKicking = true;

                  if (projectileCheckScript.ProjectileNearby()) {
                    anim.SetTrigger("isKickingBack");
                  } else {
                    anim.SetTrigger("isKicking");
                  }

                  weaponCollider.SetActive(true);
                }
              }
              // TODO: for now don't execute if double jumping, but check if it'd be necessary
            } else if (isJumping && jumpsExecuted <= 1 && !isFalling && canDropKick) { // DROPKICK
              if (effectShock > 0) {
                isShocked = true;
              } else {
                DropKick();
              }
            }
          }
        } else {
          // JUMP
          if (UserInput.IsAction(ControlActions.Jump, KeyState.Down)) {
            if (!isFrozen && isGrounded && !isShocked || (canDoubleJump && jumpsExecuted < GameData.maxJumpLimit)) {
              jumpsExecuted++;
              Jump();
            }
          }
        }

        // action
        if (UserInput.IsAction(ControlActions.Action, KeyState.Up)) {
          if (InGame.instance.chatCanvas.activeSelf) {
            // CloseChat();
          } else {
            if (nearbyInteractableObject) {
              if (nearbyInteractableObject.tag == "Portal") {
                Portal interactingPortal = nearbyInteractableObject.GetComponent<Portal>();

                // defines transitions by type
                if (interactingPortal.portalType == "cave" || interactingPortal.portalType == "gate") {
                  Helpers.ChangeScene(interactingPortal.scene, interactingPortal.transportLocation, interactingPortal.cameraPosition);
                } else {
                  TransportViaPortal(interactingPortal.transportLocation);
                }

                // defines sound play by type
                string portalSound = Helpers.GetPortalSound(interactingPortal.portalType);
                if (portalSound != "") {
                  InGame.instance.PlaySound(Helpers.GetOrException(Sounds.portalSounds, portalSound), transform.position);
                }

                // defines player direction
                if (interactingPortal.forceDirection != "") {
                  flipToPosition = interactingPortal.forceDirection;
                }
              } else if (nearbyInteractableObject.tag == "Interactable") {
                if (nearbyInteractableObject.name.Contains("Sign")) {
                  ReadSign();
                }
              }
            } else {
              if (NPCnearbyAction == "chat") {
                OpenChat();
              }
            }
          }
        }

        // arm 1
        if (!isRunning && UserInput.IsAction(ControlActions.Attack1, KeyState.Down)) {
          DecideAttackType(arm1Equipment, 1);
        }
        if (UserInput.IsAction(ControlActions.Attack1, KeyState.Up)) {
          DecideShieldRelease(arm1Equipment);
          isParrying = false;
        }

        // arm 2
        if (!isRunning && UserInput.IsAction(ControlActions.Attack2, KeyState.Down)) {
          DecideAttackType(arm2Equipment, 2);
        }
        if (UserInput.IsAction(ControlActions.Attack2, KeyState.Up)) {
          DecideShieldRelease(arm2Equipment);
          isParrying = false;
        }

        if (isDropKicking) {
          body.linearVelocity = new Vector2(body.linearVelocity.x + (jumpHeight * direction), -(float)(jumpHeight * 0.75));
        }

        if (isDead == 2) {
          if (isGrounded) {
            body.linearVelocity = Vector2.zero;
          }
        }

        // Continuously checks if consumed items should be in effect
        for (int i = 0; i < consumables.Count; i++) {
          Consumable currentConsumable = consumables[i];

          if (currentConsumable.duration != -1 && Helpers.ExceedsTime(currentConsumable.useTime, currentConsumable.duration * 1000)) {
            UpdateEffectValues(currentConsumable.key, false);
            consumables.RemoveAt(i);
            infusedMagics.Remove(currentConsumable.key.Split('-')[0]);
            InGame.instance.UpdateEffectWheel();
            UpdateEffectMagicResistances();
          }
        }
      }

      if (pauseCase == "") { // only update isRunning if it's not paused in any way
        isRunning = Helpers.IsBeyondOrUnderRange(horizontalInput, Constants.inputThreshold) && !isShocked && !isJumping && !isFalling && !isAttackingSingle;
      }

      // checks for invulnerability time
      if (isInvulnerable) {
        if (Helpers.ExceedsTime(damageStartTime, damageRecoverTime)) {
          ClearInvulnerability();
        }
      }
    }

    // UNCOMMENT ALL THESE TO START TESTING FOR PROGRAMMATIC PLAY - use the Hero - Copy animator
    // set animator parameters
    anim.SetBool("isRunning", isRunning);
    anim.SetBool("isGrounded", isGrounded);
    anim.SetBool("isFalling", isFalling);
    anim.SetBool("isJumping", isJumping);
    anim.SetBool("horizontalCollision", horizontalCollision);
    anim.SetBool("isDropKicking", isDropKicking);
    anim.SetBool("isShootingPull", isShootingPull);
    anim.SetBool("isTired", (float)currentHP / (float)maxHP <= tiredPercentageThreshold);
    anim.SetInteger("isHurt", isHurt);
    anim.SetInteger("isDead", isDead);
    anim.SetBool("isDefending", isDefending);
    anim.SetBool("isParrying", isParrying);
    anim.SetBool("isClashing", isClashing);
    anim.SetBool("isCollidingWithCeiling", isCollidingWithCeiling);
    anim.SetBool("isSlammed", isSlammed);
    anim.SetBool("isFallingSlammed", isFallingSlammed);
    anim.SetBool("isRecoveringFromSlam", isRecoveringFromSlam);
    anim.SetBool("isShocked", isShocked);

    // TO TEST outcomes, comment this out and change outcomeValue
    // if (Input.GetKeyDown(KeyCode.BackQuote))
    // {
    //   InGame.instance.chatCanvas.SetActive(true);
    //   InGame.instance.chatCanvas.GetComponent<ChatCanvas>().RunOutcome(new Outcome()
    //   {
    //     outcomeCase = "trade",
    //     outcomeValue = "money-9999|"
    //   });
    // }

  }

  public void PerformFlipAfterPortalTransition() {
    if (flipToPosition != "") {
      if ((flipToPosition == "right" && isFacingLeft) || (flipToPosition == "left" && !isFacingLeft)) {
        isFacingLeft = !isFacingLeft;
        FlipPlayer();
      }

      flipToPosition = "";
    }
  }
  
  public void DeathCheck(Action AliveAction = null, Action DeadAction = null) {
    if (currentHP > 0) {
      Action Damage = AliveAction ?? (() => PlayerHurt(isGrounded ? 2 : 3));
      Damage();
    } else {
      Action Death = DeadAction ?? (() => PlayerDying(isGrounded));
      Death();
    }
  }
  void LateUpdate() {
    UpdateCaveLightGradientCutout();

    if (effectPoisoned > 0) {
      float currentTime = Time.time * 1000;
      float nextPoisonAttackTime = poisonTime + (poisonAttackInterval * poisonAttackCounter);

      if (currentTime > poisonEffectTime + poisonEffectDuration) {
        ResetColor();
      }

      if (currentTime > nextPoisonAttackTime)  {
        TakeDamage(poisonDamage, null, false, "");

        DeathCheck(AliveAction: () => {});

        InGame.instance.PlaySound(Helpers.GetOrException(Sounds.poisonSounds, "basic"), transform.position);
        poisonEffectTime = Time.time * 1000;
        heroRenderer.color = Helpers.GetOrException(Colors.statusColors, "poisoned");

        poisonAttackCounter++;
      }
    }
  }

  private void UpdateCaveLightGradientCutout() {
    GameObject? darkness = GameObject.FindWithTag("Darkness");
    SpriteRenderer? darknessRenderer = darkness != null ? darkness.GetComponent<SpriteRenderer>() : null;
    SpriteMask? lightMask = undergroundLight != null && undergroundLight.activeInHierarchy
      ? undergroundLight.GetComponent<SpriteMask>()
      : null;

    if (darknessRenderer == null || !darknessRenderer.enabled ||
        lightMask == null || !lightMask.enabled || lightMask.sprite == null) {
      Shader.SetGlobalFloat(heroLightCutoutEnabledId, 0);
      return;
    }

    Bounds spriteBounds = lightMask.sprite.bounds;
    Transform lightTransform = lightMask.transform;
    Vector3 center = lightTransform.TransformPoint(spriteBounds.center);
    Vector3 axisX = lightTransform.TransformVector(new Vector3(spriteBounds.extents.x, 0, 0));
    Vector3 axisY = lightTransform.TransformVector(new Vector3(0, spriteBounds.extents.y, 0));

    Shader.SetGlobalVector(heroLightWorldCenterId, new Vector4(center.x, center.y, 0, 0));
    Shader.SetGlobalVector(heroLightWorldAxisXId, new Vector4(axisX.x, axisX.y, 0, 0));
    Shader.SetGlobalVector(heroLightWorldAxisYId, new Vector4(axisY.x, axisY.y, 0, 0));
    Shader.SetGlobalFloat(heroLightCutoutEnabledId, 1);
  }

  public static void DisableUndergroundLighting() {
    foreach (GameObject darkness in GameObject.FindGameObjectsWithTag("Darkness")) {
      darkness.SetActive(false);
    }

    SpriteRenderer[] caveLightRenderers = FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
    foreach (SpriteRenderer caveLightRenderer in caveLightRenderers) {
      if (caveLightRenderer.gameObject.name == "CaveLight") {
        caveLightRenderer.gameObject.SetActive(false);
      }
    }
  }

  void FixedUpdate() {
    if (isAutonomous) {
      if (isGrounded) {
        isRunning = true;
        body.linearVelocity = new Vector2(speed * bossTransitionDirection, GetGroundVerticalModifier(groundType, speed * bossTransitionDirection));
      } else {
        isFalling = true;
        anim.Play("falling-1", -1, normalizedTime: 0);
        if (mustTransitionOnAir) {
          body.linearVelocity = new Vector2(speed * bossTransitionDirection, 0);
        }
      }
    }
  }

  void DecideAttackType(string armEquipment, int armIndex) {
    armUsed = armIndex;

    if (isGrounded) {
        if (effectShock > 0) {
          isShocked = true;
        } else if (armEquipment == "") {
          isPunching = true;

          if (projectileCheckScript.ProjectileNearby()) {
            anim.SetTrigger("isUppercutting");
          } else {
            anim.SetTrigger("isPunching");
          }

          weaponCollider.SetActive(true);
        } else {
          string weaponType = Helpers.GetOrException(Objects.regularItems, armEquipment).type;

          switch (weaponType) {
            case "single":
              isAttackingSingle = true;
              weaponCollider.SetActive(true);
              anim.SetTrigger("isAttackingSingle");
            break;
            case "double":
              // TODO: consider how this gets affected while key is released and input is decreasing to zero
              if (verticalInput < -Constants.inputThreshold) {
                isParrying = true;
              } else {
                isAttackingHeavy = true;
                weaponCollider.SetActive(true);
                anim.SetTrigger("isAttackingHeavy");
              }
            break;
            case "throwable":
            case "throwable-double":
            case "throwable-food":
              isThrowing = armUsed;
              anim.SetTrigger("isThrowing");
            break;
            case "bow":
              isShootingPull = true;
            break;
            case "defense":
              if (currentShieldHP > 0) {
                isDefending = true;
              }
            break;
            default:
              Debug.Log("Case " + weaponType + " is not accounted for");
            break;
          }
        }
      } else if (isJumping || isFalling) {
        if (effectShock > 0) {
          isShocked = true;
        } else if (armEquipment == "") {
          isAirPunching = true;
          weaponCollider.SetActive(true);
          anim.SetTrigger("isAirPunching");
        } else {
          string weaponType = Helpers.GetOrException(Objects.regularItems, armEquipment).type;

          switch (weaponType) {
             case "single":
              isAirAttackSingle = true;
              weaponCollider.SetActive(true);
              anim.SetTrigger("isAirAttackSingle");
            break;
            case "double":
              isAirAttackHeavy = true;
              weaponCollider.SetActive(true);
              anim.SetTrigger("isAirAttackHeavy");
            break;
            default:
              Debug.Log("Case " + weaponType + " is not accounted for");
            break;
          }
        }
      }
  }

  void DecideShieldRelease(string armEquipment) {
    if (Helpers.IsValueInArray(Constants.shields, armEquipment)) {
      isDefending = false;
    }
  }

  public void FlipPlayer(bool hasBeenHurt = false) {
    if (flipToPosition == "right" || (hasBeenHurt && isFacingLeft)) {
      transform.localScale = Vector3.one;
    } else {
      transform.localScale = new Vector3(-1, 1, 1);
    }
  }

  void PlayerDying(bool isGrounded) {
    isDead = isGrounded ? 1 : 2;
    ClearInvulnerability();
  }

  void PlayerHurt(int hurtLevel) {
    body.linearVelocity = Vector2.zero;
    isHurt = hurtLevel;

    if (!isFrozen) {
      switch (hurtLevel) {
        case 2: // pushed away (in ground)
          body.linearVelocity = new Vector2(2 * hurtLevel * direction * (hurtFromBehind ? 1 : -1), 0);
        break;
        case 3: // thrown back (air "parabola")
          body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // prevents tunneling through walls during the fast throwback
          float throwbackVelocityX = 6 * hurtLevel * direction * (hurtFromBehind ? 1 : -1); // preserves the existing knockback direction and requested strength
          float cappedThrowbackVelocityX = Mathf.Clamp(throwbackVelocityX, -maxAirHurtHorizontalVelocity, maxAirHurtHorizontalVelocity); // bound only horizontal travel and keeps the vertical arc unchanged
          body.linearVelocity = new Vector2(cappedThrowbackVelocityX, 2 * hurtLevel); // applies the capped horizontal velocity with the original vertical velocity
        break;
      }
    }
  }

  void ConsumeProjectile(string key) {
    Item projectileUsed = items.FirstOrDefault(currItem => currItem.key == key);
    if (projectileUsed.amount == 1) {
      items.Remove(projectileUsed);

      // removes item from the equipment
      RegularItem projectileItem = Helpers.GetOrException(Objects.regularItems, key);

      // clears equipment once items run out
      switch (projectileItem.type) {
        case "throwable-double":
          arm1Equipment = "";
          arm2Equipment = "";
        break;
        case "arrow":
          Unequip(1);
          projectileEquipment = "";
          ChangeArrowContainerSprite(clear: true);
        break;
        default:
          if (isThrowing == 1) {
            arm1Equipment = "";
          } else {
            arm2Equipment = "";
          }
        break;
      }

      //recalculates stats after item removal
      UpdateStatsValues();
    } else {
      projectileUsed.amount--;
    }
  }

  void StartThrow() {
    string throwableType = Helpers.GetRegularItemKeyByName(Helpers.GetOrException(Objects.regularItems, isThrowing == 1 ? arm1Equipment : arm2Equipment).name);

    float xModifier = 1;
    if (throwableType == "axe") {
      xModifier = isFacingLeft ? 2 : 0;
    } else if (throwableType == "skeleton-king-giant-bone") {
      xModifier = isFacingLeft ? 2.25f : 0.25f;
    }

    float yModifier = 0.75f;
    if (throwableType == "axe") {
      yModifier = 0.5f;
    } else if (throwableType == "skeleton-king-giant-bone") {
      yModifier = 0.625f;
    }

    float throwableX = transform.position.x + (direction * heroWidth * xModifier);
    float throwableY = transform.position.y + (heroHeight * yModifier);

    GameObject throwableWeapon = Instantiate(Helpers.GetOrException(Objects.prefabs, "throwable"), new Vector3(throwableX, throwableY, 0), Quaternion.identity);
    Throwable throwableInstance = throwableWeapon.GetComponent<Throwable>();

    throwableInstance.isFacingLeft = isFacingLeft;
    throwableInstance.type = throwableType;
    ConsumeProjectile(throwableType);
  }

  public void Recover() {
    isHurt = 0;
    body.gravityScale = 1;
    body.interpolation = RigidbodyInterpolation2D.Interpolate;
    body.collisionDetectionMode = defaultCollisionDetectionMode; // restores discrete/continuous behavior configured on the Hero
  }

  void ClearPunch() {
    isPunching = false;
    weaponCollider.SetActive(false);
  }

  void ClearAirPunch() {
    isAirPunching = false;
    weaponCollider.SetActive(false);
  }

  void ClearAttackSingle() {
    isAttackingSingle = false;
    armUsed = 0;
    weaponCollider.SetActive(false);
  }

  void ClearAirAttackSingle() {
    isAirAttackSingle = false;
    armUsed = 0;
    weaponCollider.SetActive(false);
  }

  void ClearAirAttackHeavy() {
    isAirAttackHeavy = false;
    armUsed = 0;
    weaponCollider.SetActive(false);
  }

  void ClearKick() {
    isKicking = false;
    weaponCollider.SetActive(false);
  }

  void ClearThrow() {
    isThrowing = 0;
  }

  void AddShock() {
    Instantiate(Helpers.GetOrException(Objects.prefabs, "shock-particle"), new Vector2(transform.position.x, transform.position.y + (heroHeight / 2)), Quaternion.identity, transform);
    InGame.instance.PlaySound(Helpers.GetOrException(Sounds.explosionSounds, "shock"), transform.position);
  }

  void ClearShock() {
    isShocked = false;
    GameObject.Destroy(transform.Find("ShockParticle(Clone)").gameObject);
  }


  // TODO: rather than creating and firing at different times in the animation, ensure the refactored arrow script fires immediately after creating (when the player sprite changes to release the bow)
  void CreateArrow() {
    Vector2 containerPosition = transform.Find("ArrowContainer").transform.position;
    GameObject currentArrow = Instantiate(Helpers.GetOrException(Objects.prefabs, "arrow"), new Vector2(containerPosition.x, containerPosition.y), Quaternion.identity);
    Arrow arrowScript = currentArrow.GetComponent<Arrow>();
    arrowScript.isFacingLeft = isFacingLeft;
    arrowScript.type = projectileEquipment;
    ConsumeProjectile(projectileEquipment);
  }

  void ClearShootingPull() {
    isShootingPull = false;
  }

  void AdjustGroundType() {
    if (tempGroundType != "") {
      // Restore the pre-attack slope only if the feet still have support.
      groundType = HasGroundSupport() ? tempGroundType : "level";
      tempGroundType = "";
    }
  }

  void ClearAttackHeavy() {
    isAttackingHeavy = false;
    armUsed = 0;
    weaponCollider.SetActive(false);
    AdjustGroundType();
  }

  void DropDefense() {
    isDefending = false;
  }

  public void Clash() {
    isClashing = true;
  }

  public void FinishCeilingCollision() {
    isCollidingWithCeiling = false;
    Fall();
  }

  void DropParry() {
    body.linearVelocity = Vector2.zero;

    isClashing = false;
    isParrying = false;
  }

  public void OnGUI() {
    string guiLabel = showDebug ? "HP: " + currentHP + "\n" +
                      "Defending: " + isDefending + "\n" +
                      "Parrying: " + isParrying + "\n" +
                      "Clashing: " + isClashing + "\n" +
                      "Running: " + isRunning + "\n" +
                      "Grounded: " + isGrounded + "\n" +
                      "Falling: " + isFalling + "\n" +
                      "Jumping: " + isJumping + "\n" +
                      "horizontalCollision: " + horizontalCollision + "\n" +
                      "Attack_Single: " + isAttackingSingle + "\n" +
                      "Attack_Heavy: " + isAttackingHeavy + "\n" +
                      "Air_Attack_Single: " + isAirAttackSingle + "\n" +
                      "Air_Attack_Heavy: " + isAirAttackHeavy + "\n" +
                      "Kick: " + isKicking + "\n" +
                      "Drop_Kick: " + isDropKicking + "\n" +
                      "Punching: " + isPunching + "\n" +
                      "Air_Punch: " + isAirPunching + "\n" +
                      "Throwing: " + (isThrowing > 0) + "\n" +
                      "Shooting: " + isShootingPull + "\n" +
                      "Shield HP: " + currentShieldHP + "\n" : "";
    GUI.Label(new Rect(0, 0, 200, 400), guiLabel);
  }

  private void OnDrawGizmos() {
    Helpers.DrawVelocityGizmoLabel(transform, heroHeight / 2f + 0.25f);
  }

  private void Fall() {
    ToggleAirCheck(true);

    isGrounded = false;
    isFalling = true;

    // TODO: this is for the odd case when a slam doesn't activate upon wall contact, so the player can move once on the ground
    if (isSlammed || isFallingSlammed || isRecoveringFromSlam) {
      isSlammed = false;
      isFallingSlammed = false;
      isRecoveringFromSlam = false;
    }

    DropDefense();
  }

  private bool HasGroundSupport() {
    return HasPhysicalGroundSupport() || IsGroundedOnNearbyIncline();
  }

  private bool IsGroundedOnNearbyIncline() {
    return isGrounded && IsOnIncline() && !isJumping && HasInclineAtFeet();
  }

  private bool HasPhysicalGroundSupport() {
    if (collidingBottom) {
      return true;
    }

    landingSupportContacts.RemoveWhere(collider => collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy || collider.isTrigger || !heroCollider.IsTouching(collider));

    if (landingSupportContacts.Count > 0) {
      return true;
    }

    return false;
  }

  private bool HasInclineAtFeet() {
    Bounds bottomBounds = directionCheckBottomCollider.bounds;
    Collider2D[] nearbyColliders = Physics2D.OverlapBoxAll(bottomBounds.center, bottomBounds.size, 0f);

    return nearbyColliders.Any(collider => collider.CompareTag("Incline"));
  }

  public void Jump(bool clearDropKick = false) {
    // if performing the double jump
    if (jumpsExecuted > 1) {
      // TODO: modify so it doesn't use 1 but uses a number based on equipment
      anim.Play("jumping-double-1");
    }

    // resets collision with ceiling to avoid that animation upon starting jump
    isCollidingWithCeiling = false;

    CacheGroundTypeForAirborneMovement();
    ToggleAirCheck(true);

    if (clearDropKick) {
      isDropKicking = false;
      isFalling = false;
      canFlipOnAir = true;
      weaponCollider.SetActive(false);
    }

    body.linearVelocity = new Vector2(body.linearVelocity.x, jumpHeight);

    isJumping = true;
    isFalling = false;
    isGrounded = false;
  }

  private void DropKick() {
    canFlipOnAir = false;
    CacheGroundTypeForAirborneMovement();
    isDropKicking = true;
    weaponCollider.SetActive(true);
  }

  public void EnterIncline(Collider2D inclineCollider) {
    if (collidingTop) return;

    groundType = inclineCollider.GetComponent<Incline>().inclineFromRight;
    if (!isGrounded || isJumping || isFalling || isDropKicking) {
      CacheGroundTypeForAirborneMovement();
    }
  }

  public void ExitIncline(Collider2D inclineCollider) {
    if (!isGrounded || isJumping || isFalling || isDropKicking) {
      CacheGroundTypeForAirborneMovement();
    }

    Bounds frontBounds = directionCheckFrontCollider.bounds;
    Collider2D[] overlappingColliders = Physics2D.OverlapBoxAll(frontBounds.center, frontBounds.size, 0f);
    Collider2D nextIncline = overlappingColliders.FirstOrDefault(overlap => overlap != inclineCollider && overlap.CompareTag("Incline"));

    if (nextIncline != null) {
      groundType = nextIncline.GetComponent<Incline>().inclineFromRight;
    } else {
      groundType = "level";
      if (isGrounded && !isJumping && !isFalling && !isDropKicking) {
        body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
      }
    }
  }

  private void OnTriggerEnter2D(Collider2D col) {
    string colTag = col.gameObject.tag;

    if (colTag == "Zone") {
      Zone zoneScript = col.gameObject.GetComponent<Zone>();

      ApplyZoneSpecs(zoneScript);
    } else if (colTag == "DamageExplosion") {
      Explosion currentExplosion = col.gameObject.GetComponent<Explosion>();

      if (!currentExplosion.hasDamaged) {
        ReceiveExplosionDamage(col.gameObject.GetComponent<Explosion>(), col.ClosestPoint(transform.position));
        currentExplosion.hasDamaged = true;
      }
    } else if (colTag == "Explosion") {
      Explosion currentExplosion = col.gameObject.GetComponent<Explosion>();

      if (currentExplosion.type == "bomb" && !currentExplosion.hasDamaged) {
        ReceiveExplosionDamage(col.gameObject.GetComponent<Explosion>(), col.ClosestPoint(transform.position));
        currentExplosion.hasDamaged = true;
      }
    }
  }

  private void OnTriggerExit2D(Collider2D col) {
    string colTag = col.gameObject.tag;

    if (colTag == "Zone") {
      if (!Helpers.Intersects(heroCollider, col.gameObject.GetComponent<PolygonCollider2D>())) {
        Zone overlappingZone = GetOverlappingZone(col);
        if (overlappingZone != null) {
          ApplyZoneSpecs(overlappingZone);
        } else {
          jumpHeight = GameData.playerJumpHeight * (1 + (effectJump / 10));
          anim.speed = 1 + (effectSpeed / 10);
          moveSpeed = GameData.playerMovementSpeed;
          moveFriction = GameData.playerMovementFriction;
          groundMaterial = "";
        }
      }
    }
  }

  private void ApplyZoneSpecs(Zone zone) {
    ZoneSpecs zoneSpecs = Helpers.GetOrException(Objects.zoneSpecs, zone.type);

    jumpHeight = zoneSpecs.jumpHeight * (1 + (effectJump / 10));
    anim.speed = zoneSpecs.animSpeed * (1 + (effectSpeed / 10));
    moveSpeed = zoneSpecs.moveSpeed;
    moveFriction = zoneSpecs.moveFriction;
    groundMaterial = zoneSpecs.groundMaterial;
  }

  private Zone GetOverlappingZone(Collider2D exitingZone) {
    // first, find colliders still overlapping the hero after the exiting zone is removed
    Bounds bounds = heroCollider.bounds;
    Collider2D[] overlappingColliders = Physics2D.OverlapBoxAll(bounds.center, bounds.size, 0f);
    Zone fallbackZone = null;

    foreach (Collider2D overlappingCollider in overlappingColliders) {
      // the zone being exited and any colliders that are not surface zones must be ignored
      if (overlappingCollider == exitingZone || overlappingCollider.gameObject.tag != "Zone") {
        continue;
      }

      Zone zone = overlappingCollider.gameObject.GetComponent<Zone>();
      // if no zone matches the current material, use zone as a fallback
      if (fallbackZone == null) {
        fallbackZone = zone;
      }

      // preserve the current surface while another zone with that material overlaps
      ZoneSpecs zoneSpecs = Helpers.GetOrException(Objects.zoneSpecs, zone.type);
      if (zoneSpecs.groundMaterial == groundMaterial) {
        return zone;
      }
    }

    // use any remaining zone, or null if the hero overlaps none
    return fallbackZone;
  }

  private void CacheGroundTypeForAirborneMovement() {
    if (groundType != "level") {
      tempGroundType = groundType;
      tempGroundTypeIsAirborneCache = true;
    }
  }

  private void RestoreGroundTypeAfterLanding() {
    if (!tempGroundTypeIsAirborneCache) return;

    Bounds bottomBounds = directionCheckBottomCollider.bounds;
    Collider2D[] overlappingColliders = Physics2D.OverlapBoxAll(bottomBounds.center, bottomBounds.size, 0f);
    Collider2D landingIncline = overlappingColliders.FirstOrDefault(overlap => overlap.CompareTag("Incline"));

    if (landingIncline != null) {
      groundType = landingIncline.GetComponent<Incline>().inclineFromRight;
    } else if (HasInclineAtFeet()) {
      groundType = tempGroundType;
    } else {
      groundType = "level";
    }

    tempGroundType = "";
    tempGroundTypeIsAirborneCache = false;
  }

  // gets the ground collision direction based on different states of movement:
  // - if falling, it should always be bottom collision
  // - if jumping, it should never be bottom collision
  //   - check front. If colliding, check step over. If it fails, bump back
  //   - If front is not colliding, check back. If colliding, BuildCompression forward
  // TODO: no top value is yet returned as no issues have arisen from the top. Investigate for possible scenarios
  private string GetGroundCollisionDirection() {
    if (!isFalling) {
      if (isJumping) {
        if (collidingFront) {
          return "front";
        } else if (collidingBack) {
          return "back";
        }
      }
    }

    return "bottom";
  }

  public void SetCollisionDirection(string direction, bool collidingValue) {
    switch (direction) {
      case "top":
        collidingTop = collidingValue;
      break;
      case "front":
        collidingFront = collidingValue;
      break;
      case "bottom":
        collidingBottom = collidingValue;
      break;
      case "back":
        collidingBack = collidingValue;
      break;
    }
  }

  public void SetHorizontalContact(Collider2D collider, string side, bool isTouching) {
    if (collider == null) return;

    HashSet<Collider2D> contacts = side == "front" ? frontBlockingContacts : backBlockingContacts;
    if (isTouching && !collider.isTrigger &&
        (collider.CompareTag("Wall") || Helpers.IsValueInArray(Constants.nonHorizontalCollidableObjects, collider.tag))) {
      contacts.Add(collider);
    } else {
      contacts.Remove(collider);
    }

    UpdateHorizontalCollisionState();
  }

  private void UpdateHorizontalCollisionState() {
    RemoveInvalidHorizontalContacts(frontBlockingContacts);
    RemoveInvalidHorizontalContacts(backBlockingContacts);
    horizontalCollision = frontBlockingContacts.Count > 0 || backBlockingContacts.Count > 0;
  }

  private static void RemoveInvalidHorizontalContacts(HashSet<Collider2D> contacts) {
    contacts.RemoveWhere(collider =>
      collider == null ||
      !collider.enabled ||
      !collider.gameObject.activeInHierarchy ||
      collider.isTrigger ||
      !(collider.CompareTag("Wall") || Helpers.IsValueInArray(Constants.nonHorizontalCollidableObjects, collider.tag))
    );
  }

  private bool IsHorizontalMovementBlocked(float horizontalInput) {
    if (horizontalInput * direction > Constants.inputThreshold) {
      return frontBlockingContacts.Count > 0;
    }

    if (horizontalInput * direction < -Constants.inputThreshold) {
      return backBlockingContacts.Count > 0;
    }

    return false;
  }

  public void SetGroundContact(Collider2D collider, bool isTouching) {
    if (isTouching) {
      bottomGroundContacts.Add(collider);
    } else {
      bottomGroundContacts.Remove(collider);
    }

    bottomGroundContacts.RemoveWhere(contact => contact == null);
    collidingBottom = bottomGroundContacts.Count > 0;
  }

  public void SetCeilingContact(Collider2D collider, bool isTouching) {
    if (collider == null) return;

    if (isTouching && !collider.isTrigger) {
      ceilingContacts.Add(collider);
    } else {
      ceilingContacts.Remove(collider);
    }

    ceilingContacts.RemoveWhere(contact =>
      contact == null ||
      !contact.enabled ||
      !contact.gameObject.activeInHierarchy ||
      contact.isTrigger
    );
    collidingTop = ceilingContacts.Count > 0;
  }

  public Bounds GetVisualBounds() {
    return heroRenderer.bounds;
  }

  public void ModifyPosition(Vector2 newPosition) {
    transform.position = newPosition;
  }

  public void StepOver(float stepOverHeight) {
    ModifyPosition(new Vector2(transform.position.x + (heroWidth * direction), transform.position.y + stepOverHeight));
    ToggleAirCheck(false);
    jumpsExecuted = 0;
    isGrounded = true;
    groundSupportLostAt = -1f;
    blockedDirection = "";
    isFalling = false;
    isJumping = false;
  }

  // moves the player back a bit to ensure behavior is correct
  public void Bump(float bumpX = 0, float bumpY = 0, string specificBlockDirection = "", bool isBackWallContact = false) {
    bool shouldSlam = isHurt == 3 && isBackWallContact;
    if (isHurt == 3) {
      bumpX = 0f;
    }

    // a wall bump ends the jump and consumes remaining midair jumps until landing.
    isGrounded = false;
    isJumping = false;
    isFalling = true;
    jumpsExecuted = GameData.maxJumpLimit;
    ToggleAirCheck(true);
    blockedDirection = specificBlockDirection != "" ? specificBlockDirection : (isFacingLeft ? "left" : "right");
    wallBumpRecoilVelocity = bumpX == 0f
      ? 0f
      : Mathf.Sign(bumpX) * Mathf.Max(speed + effectSpeed, Mathf.Abs(body.linearVelocity.x)) * 0.5f;
    wallBumpRecoilRemaining = wallBumpRecoilVelocity == 0f ? 0f : wallBumpRecoilDuration;
    body.linearVelocity = new Vector2(wallBumpRecoilVelocity, Mathf.Min(body.linearVelocity.y, 0f));
    float bumpDistanceMultiplier = effectSpeed > 0f ? speedBoostWallBumpDistanceMultiplier : 1f;

    if (shouldSlam) {
      int wallSide = specificBlockDirection == "right" ? 1 : -1;
      ResolveHurtWallSlam(wallSide);
    } else {
      ModifyPosition(new Vector2(transform.position.x + bumpX * bumpDistanceMultiplier, transform.position.y + bumpY));
    }
  }

  private bool IsTopLandingContact(Collision2D collision, Collider2D heroCollisionCollider) {
    for (int i = 0; i < collision.contactCount; i++) {
      ContactPoint2D contact = collision.GetContact(i);
      Vector2 towardHero = (Vector2)heroCollisionCollider.bounds.center - contact.point;
      Vector2 normalTowardHero = contact.normal;

      if (Vector2.Dot(normalTowardHero, towardHero) < 0f) {
        normalTowardHero = -normalTowardHero;
      }

      if (normalTowardHero.y >= 0.5f) {
        return true;
      }
    }

    return false;
  }

  private bool IsBottomCeilingContact(Collision2D collision, Collider2D heroCollisionCollider) {
    for (int i = 0; i < collision.contactCount; i++) {
      ContactPoint2D contact = collision.GetContact(i);
      Vector2 towardHero = (Vector2)heroCollisionCollider.bounds.center - contact.point;
      Vector2 normalTowardHero = contact.normal;

      if (Vector2.Dot(normalTowardHero, towardHero) < 0f) {
        normalTowardHero = -normalTowardHero;
      }

      if (normalTowardHero.y <= -0.5f) {
        return true;
      }
    }

    return false;
  }

  private bool IsUpwardCeilingCollision(Collision2D collision) {
    bool isRisingJump = body.linearVelocity.y > Constants.yAirVelocityThreshold && !isFalling && (isJumping || jumpsExecuted > 1);

    return collidingTop && ceilingContacts.Contains(collision.collider) && isRisingJump && IsBottomCeilingContact(collision, collision.otherCollider);
  }

  private void StartCeilingCollision() {
    if (isCollidingWithCeiling) return;

    isCollidingWithCeiling = true;
    anim.Play("ceiling-collision-1", -1, 0f);
  }

  private string GetMaterialByTag(string tag) {
    switch (tag) {
      case "Breakable":
        return "box";
      case "Interactable":
        // TODO: consider if any other interactables (e.g. not chests) require a different material
        return "interactable";
      default:
        Debug.Log($"Unknown tag for falling sound: {tag}");
        return "";
    }
  }

  private void MainCollisionLogic(Collider2D collider, Collider2D otherCollider, string colTag, Collision2D collision) {
    if (Helpers.IsValueInArray(Constants.landingObjects, colTag)) {
      if (otherCollider.tag == "Hero") {
        if (IsTopLandingContact(collision, otherCollider)) {
          bool wasAirborne = !isGrounded || isFalling || isJumping || isDropKicking;
          if (!wasAirborne) {
            return;
          }

          if (collider.tag == "Floor" && isFalling) {
            PerformGroundFall();
          } else if  (collider.tag == "Breakable") {
            PlayFallingSound("character", "box");
          } else if (collider.tag == "Interactable") {
            PlayFallingSound("character", GetMaterialByTag(collider.tag));
          }

          ToggleAirCheck(false);
          jumpsExecuted = 0;
          isGrounded = true;
          groundSupportLostAt = -1f;
          blockedDirection = "";
          // TODO: Consider if it's ever necessary to perform y position modification to ensure it gets rounded
          // transform.position = new Vector2(transform.position.x, Mathf.Round(transform.position.y));
          isFalling = false;
          isJumping = false;
          // isJetpackUp = false;
          horizontalCollision = false;
          isDropKicking = false;
          RestoreGroundTypeAfterLanding();

          if (isHurt == 3) {
            Recover();
          }

          // disable air attack animations if these haven't finished when player hits ground
          isAirPunching = false;
          // isAirShooting = false;
          isAirAttackSingle = false;
          isAirAttackHeavy = false;

          weaponCollider.SetActive(false);
        } else {
          if (collidingBottom) {
            UpdateHorizontalCollisionState();
            ClearAirAttackSingle();
          }
        }
      }
    }
  }

  private void UpdateLandingSupportContact(Collision2D collision) {
    Collider2D groundCollider = collision.collider;
    if (collision.otherCollider.tag != "Hero" ||
        !Helpers.IsValueInArray(Constants.landingObjects, groundCollider.tag) ||
        groundCollider.isTrigger ||
        (isJumping && body.linearVelocity.y >= Constants.yAirVelocityThreshold) ||
        !IsTopLandingContact(collision, collision.otherCollider)) {
      landingSupportContacts.Remove(groundCollider);
      return;
    }

    landingSupportContacts.Add(groundCollider);
  }

  public bool isFightingBoss = false;

  private void OnCollisionEnter2D(Collision2D col) {
    Collider2D collider = col.collider;
    Collider2D otherCollider = col.otherCollider;
    string colTag = col.gameObject.tag;

    // resolves hurt knockback against the solid Wall collider if a thin direction trigger was skipped
    if (HandleHurtWallCollision(col)) {
      return;
    }

    // TODO: consider the use of collisionDirection and remove it if not needed
    collisionDirection = GetGroundCollisionDirection();

    if (IsUpwardCeilingCollision(col)) {
      StartCeilingCollision();
    } else {
      UpdateLandingSupportContact(col);
      MainCollisionLogic(collider, otherCollider, colTag, col);

      if (IsOnIncline() && isFalling) {
        GroundOnIncline();
      }
    }
  }

  // uses solid contact as a fallback for high-speed hurt knockback that misses a direction trigger
  private bool HandleHurtWallCollision(Collision2D collision) {
    // ignore non-hurt, grounded, and non-Hero-body contacts
    if (isHurt != 3 ||
        isGrounded ||
        collision.otherCollider != heroCollider ||
        !collision.collider.CompareTag("Wall")) {
      return false;
    }

    // find which side of the Hero the solid wall contacted from using the contact normal
    int wallSide = blockedDirection == "right" ? 1 : blockedDirection == "left" ? -1 : 0;
    Vector2 wallContactPoint = Vector2.zero;
    for (int i = 0; i < collision.contactCount; i++) {
      ContactPoint2D contact = collision.GetContact(i);
      Vector2 normalTowardHero = contact.normal;

      if (wallSide == 0) {
        Vector2 towardHero = (Vector2)heroCollider.bounds.center - contact.point;
        if (Vector2.Dot(normalTowardHero, towardHero) < 0f) {
          normalTowardHero = -normalTowardHero;
        }
      }

      if (Mathf.Abs(normalTowardHero.x) >= 0.5f) {
        if (wallSide == 0) {
          wallSide = normalTowardHero.x < 0f ? 1 : -1;
        }
        wallContactPoint = contact.point;
        break;
      }
    }

    if (wallSide == 0) {
      return false;
    }

    bool isBackWallContact = isFacingLeft ? wallSide > 0 : wallSide < 0;
    if (isBackWallContact && !isSlammed) {
      ResolveHurtWallSlam(wallSide);
    } else if (!isBackWallContact && !isSlammed && blockedDirection == "") {
      FinishActionFromWallBump(wallSide);
    }

    float targetCenterX = wallContactPoint.x -
      wallSide * (heroCollider.bounds.extents.x + Physics2D.defaultContactOffset);
    float correctionX = targetCenterX - heroCollider.bounds.center.x;
    if (wallSide * correctionX < 0f) {
      body.position += Vector2.right * correctionX;
      transform.position = body.position;
    }

    return true;
  }

  public void ResolveHurtWallSlam(int wallSide) {
    if (isSlammed) return;

    body.linearVelocity = new Vector2(0f, Mathf.Min(body.linearVelocity.y, 0f));
    body.interpolation = RigidbodyInterpolation2D.None;
    isSlammed = true;

    float worldUnitsPerPixel = heroRenderer.bounds.size.x / heroRenderer.sprite.rect.width;
    Vector2 separation = Vector2.left * (wallSide * slamWallSeparationPixels * worldUnitsPerPixel);
    Vector2 slamPosition = body.position + separation;
    body.position = slamPosition;
    transform.position = slamPosition;
  }

  private void OnCollisionStay2D(Collision2D col) {
    if (IsUpwardCeilingCollision(col)) {
      StartCeilingCollision();
      return;
    }

    UpdateLandingSupportContact(col);
  }

  private void OnCollisionExit2D(Collision2D col) {
    landingSupportContacts.Remove(col.collider);
  }

  public void ReceiveThrowable(GameObject throwable, Vector2 contactPoint, string sound) {
    Throwable throwableInstance = throwable.GetComponent<Throwable>();

    float currentX = transform.position.x;
    float throwableX = throwable.transform.position.x;
    string throwableType = throwableInstance.type;
    float criticalRate = throwableInstance.criticalRate;
    bool isCritical = Helpers.IsCritical(criticalRate);

    ReceiveFlyingWeapon(contactPoint, currentX, throwableX, throwableType, criticalRate, isCritical, sound);
  }

  public void ReceiveProjectile(float xPosition, Vector2 contactPoint, string sound) {
    float currentX = transform.position.x;

    // TODO: ensure properties for other enemy throwables besides the king-bone are implemented, along with different sounds for impact
    ReceiveFlyingWeapon(contactPoint, currentX, xPosition, type: "skeleton-king-giant-bone", criticalRate: 0, isCritical: false, sound);
  }

  public void ReceiveFlyingWeapon(Vector2 contactPoint, float currentX, float flyingX, string type, float criticalRate, bool isCritical, string sound) {
    hurtFromBehind = (currentX < flyingX && isFacingLeft) || (currentX > flyingX && !isFacingLeft);
    bool mustTakeDamage = (!isDefending || (isDefending && hurtFromBehind)) && (!isParrying || (isParrying && hurtFromBehind));

    if (hurtFromBehind) {
      FlipPlayer(true);
    }

    int flyingDamage = Helpers.GetDamage(type);

    if (mustTakeDamage) {
      int damage = (stamina + (int)equippedSTA + (int)effectSTA) - (flyingDamage * (isCritical ? 2 : 1));
      TakeDamage(damage < 0 ? Math.Abs(damage) : Constants.minimumDamageDealt, contactPoint, isCritical, sound);

      DeathCheck();
    } else {
      if (isDefending) {
        int shieldDefense = armUsed == 1 ? equippedDEF1 : equippedDEF2;

        if (flyingDamage <= shieldDefense) {
          currentShieldHP--;
        } else {
          DropDefense();
          currentShieldHP--;
          int damage = (stamina + (int)equippedSTA + shieldDefense + (int)effectSTA) - (flyingDamage * (isCritical ? 2 : 1));
          TakeDamage(damage < 0 ? Math.Abs(damage) :  Constants.minimumDamageDealt, contactPoint, isCritical, sound);

          DeathCheck();
        }
      }

      if (currentShieldHP == 0) {
        shieldDropTime = Time.time * 1000;
        DropDefense();
      }
      if (isParrying) {
        Clash();
      }
    }
  }

  public void ReceiveExplosionDamage(Explosion explosion, Vector2 contactPoint) {
    ReceiveAttack(contactPoint, xPosition: explosion.transform.position.x, atk: explosion.damage, attackType: "", criticalRate: -1);
  }

  public void ReceiveEnemyAttack(GameObject enemy, Vector2 contactPoint, string elementalMagic = "", bool bewitch = false) {
    Enemy enemyScript = enemy.GetComponent<Enemy>();

    ReceiveAttack(contactPoint, xPosition: enemyScript.transform.position.x, atk: enemyScript.atk, attackType: enemyScript.normalAttackType, criticalRate: enemyScript.criticalRate, elementalMagic,  isAttacking: enemyScript.isAttacking, enemyScript, bewitch);
  }

  public void ReceiveAttack(Vector2 contactPoint, float xPosition, int atk, string attackType, float criticalRate, string elementalMagic = "", bool isAttacking = true, Enemy enemyScript = null, bool bewitch = false) {
    if (isAttacking) {
      float currentX = transform.position.x;
      float enemyX = xPosition;

      bool mustTakeDamage = (!isDefending || (isDefending && hurtFromBehind)) && (!isParrying || (isParrying && hurtFromBehind));      

      if (mustTakeDamage) {
        if (elementalMagic != "") {
          string[] elementalMagicGroup = elementalMagic.Split('-');
          string magicElement = elementalMagicGroup[0];
          string magicLevel = elementalMagicGroup[1];

          bool resistsElementalDamage = magicResistances.FirstOrDefault(resistance => resistance.name == magicElement).frequency > 0 || effectMagicResistances.FirstOrDefault(resistance => resistance.name == magicElement).frequency > 0;

          if (!resistsElementalDamage) {
            InGame.instance.PlaySound(Helpers.GetOrException(Sounds.elementDamageSounds, magicElement), transform.position);

            // treat magical damages as consumables so they can be displayed in the effect wheel
            // TODO: consider how these would be removed when applying the magic medicine
            RegularItem elementalMagicItem = Helpers.GetOrException(Objects.regularItems, elementalMagic);
            AddConsumable(new Consumable(){key=elementalMagic, duration=(float)elementalMagicItem.effects.duration, useTime=Time.time * 1000});

            if (magicElement == "ice") {
              isFrozen = true;
              anim.enabled = false;
              heroRenderer.sprite = Helpers.GetOrException(Sprites.heroFrozenSprites, bodyEquipment);
              heroCollider.enabled = false;

              // "freezes" the hero in place by clearing velocity and enabling position constraints
                body.linearVelocity = Vector2.zero;
                body.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

              Vector2 iceBlockPosition = new Vector2(transform.position.x, transform.position.y + (heroHeight / 2));
              GameObject iceBlock = Instantiate(Helpers.GetOrException(Objects.prefabs, $"ice-block-{UnityEngine.Random.Range(1, 6)}"), iceBlockPosition, Quaternion.identity, transform);
              IceEffect iceEffect = iceBlock.AddComponent<IceEffect>();
              currentIceEffect = iceEffect;

              // copies the PolygonCollider2D from the ice block prefab to pass it to the hero, then destroy the prefab one to avoid physics with it
                PolygonCollider2D sourceCollider = iceBlock.GetComponent<PolygonCollider2D>();
                Vector2[] colliderShapePoints = sourceCollider.points;

                PolygonCollider2D targetCollider = gameObject.AddComponent<PolygonCollider2D>();
                targetCollider.points = colliderShapePoints;
                // add offset to match with the sprite location
                targetCollider.offset = Constants.frozenSpriteOffset;
                Destroy(sourceCollider);
                // also destroy the rigid body it normally uses for enemy ice blocks
                Destroy(iceBlock.GetComponent<Rigidbody2D>());

              GameObject iceCrack = Instantiate(Helpers.GetOrException(Objects.prefabs, "ice-crack"), new Vector2(transform.position.x, transform.position.y + (heroHeight * 0.75f)), Quaternion.identity, transform);
              currentIceCrack = iceCrack;

              int effectStrength = (int)elementalMagicItem.effects.iceStrength;
              currentIceEffect.strength = effectStrength;
              currentIceEffect.totalStrength = effectStrength;

              currentIceEffect.hero = this;
              currentIceEffect.consumableKey = elementalMagic;
              currentIceEffect.iceCrack = currentIceCrack;
            }
          }
        }

        bool isCritical = bewitch ? true : Helpers.IsCritical(criticalRate);

        float magicDamageMultiplier = Helpers.GetDefensiveMultiplier(elementalMagic != "" ? elementalMagic.Split('-')[0] : "", infusedMagics);

        float rawDamage = bewitch ? -(currentHP - Constants.minimumDamageDealt) : ((stamina + (int)equippedSTA + (int)effectSTA) * (effectStamina >= 1 ? 1 : 0)) - (atk * (isCritical ? 2 : 1) * magicDamageMultiplier);
        int damage = (int)(rawDamage - (rawDamage % Constants.minimumDamageDealt));

        // TODO: modify first argument based on different attack type used by the enemy
        TakeDamage(damage < 0 ? Math.Abs(damage) : (damage == 0 && bewitch ? 0 : Constants.minimumDamageDealt), contactPoint, isCritical, attackType);

        DeathCheck(DeadAction: () => {
          if (isGrounded) {
            PlayerDying(isGrounded);
          } else {
            // when dying while on air, a throwback sequence would execute, deciding towards its end how the player shows their death
            PlayerHurt(3);
          }
        });
      } else {
        if (isDefending) {
          int shieldDefense = armUsed == 1 ? equippedDEF1 : equippedDEF2;

          if (bewitch || atk <= shieldDefense) {
            InGame.instance.Block(shieldCollider.transform.position, !isFacingLeft);
            currentShieldHP--;
          } else {
            DropDefense();
            currentShieldHP--;
            bool isCritical = Helpers.IsCritical(criticalRate);

            float magicDamageMultiplier = Helpers.GetDefensiveMultiplier(elementalMagic != "" ? elementalMagic.Split('-')[0] : "", infusedMagics);

            float rawDamage = (stamina + (int)equippedSTA + shieldDefense + (int)effectSTA) - (atk * (isCritical ? 2 : 1) * magicDamageMultiplier);
            int damage = (int)(rawDamage - (rawDamage % Constants.minimumDamageDealt));

            // TODO: modify first argument based on different attack type used by the enemy
            TakeDamage(damage < 0 ? Math.Abs(damage) :  Constants.minimumDamageDealt, contactPoint, isCritical, attackType);

            DeathCheck();
          }
        }

        if (currentShieldHP == 0) {
          shieldDropTime = Time.time * 1000;
          DropDefense();
        }
        if (isParrying) {
          InGame.instance.Block(weaponCollider.transform.position, !isFacingLeft);
          Clash();
          if (enemyScript != null) {
            enemyScript.stunOnAttack = true;
          }
        }
      }

      // decide if player is hurt from behind at the end to ensure any special states (e.g. frozen)
      // can be taken into account (e.g. cannot flip when hurt from behind when frozen, as it implies
      // the hero can move even when frozen)
      hurtFromBehind = !isFrozen && ((currentX < enemyX && isFacingLeft) || (currentX > enemyX && !isFacingLeft));
      if (hurtFromBehind) {
        FlipPlayer(true);
      }
    }
  }

  public void ReceiveSmashWave(int damage, Vector2? damagePosition = null) {
    int damageReceived = (stamina + (int)equippedSTA) - damage;
    int actualDamage = damageReceived < 0 ? Math.Abs(damageReceived) : Constants.minimumDamageDealt;
    TakeDamage(actualDamage, damagePosition);
    if (currentHP > actualDamage) {
      PlayerHurt(3);
    } else {
      // TODO: change to false once the dead-2 animation is implemented
      PlayerDying(isGrounded: true);
    }
  }

  public void TakeDamage(int damage, Vector2? damagePosition = null, bool? isCritical = false, string soundType = "") {
    // if the damage received is greater or equal than the current HP, the display width must be the current HP
    int damageToDisplay = damage;
    if (damage >= currentHP) {
      damageToDisplay = currentHP;
    }

    currentHP -= damage;

    if (currentHP < 0) {
      currentHP = 0;
    }

    // TODO: consider if this should go into the BarCanvas class
    GameObject barDecrement = Instantiate(Helpers.GetOrException(Objects.prefabs, "bar-decrement"), Vector2.zero, Quaternion.identity);
    int damageWidth = (maxHP > Constants.maxHPDisplayableLimit ? (int)(Constants.maxHPDisplayableLimit * ((float)damageToDisplay/(float)maxHP)) : damageToDisplay) * Constants.containerMultiplier + (int)Constants.hpAdjustDifference;
    barDecrement.transform.SetParent(InGame.instance.hpBarContainer.transform, false);
    barDecrement.GetComponent<BarDecrement>().width = damageWidth;
    barDecrement.GetComponent<BarDecrement>().type = "hp";

    if (Settings.showDamage) {
      // TODO: consider changing the Hero colliders for damage so the connecting point is higher
      Vector2 position = damagePosition == null ? new Vector2(transform.position.x, transform.position.y + heroHeight / 2) : new Vector2(damagePosition.Value.x, damagePosition.Value.y + heroHeight / 2);
      InGame.instance.DrawDamage(position, damage, isCritical, soundType);
    }

    if (!isFrozen && effectPoisoned <= 0 && !isInvulnerable) {
      damageStartTime = Time.time * 1000;
      isInvulnerable = true;
      body.mass = 0;
    }

    // TODO: for testing purposes. Remove once magic can be spent by other means
    SpendMagic(damage);
  }

  public void SpendMagic(int value) {
    // if the value spent is greater than or equal to the current MP, the display width must be the current MP
    int mpSpentToDisplay = value;
    if (value >= currentMP) {
      mpSpentToDisplay = currentMP;
    }

    currentMP -= value;

    if (currentMP < 0) {
      currentMP = 0;
    }

    if (canCastMagic) {
      GameObject barDecrement = Instantiate(Helpers.GetOrException(Objects.prefabs, "bar-decrement"), Vector2.zero, Quaternion.identity);
      int mpSpentWidth = (maxMP > Constants.maxMPDisplayableLimit ? (int)(Constants.maxMPDisplayableLimit * ((float)mpSpentToDisplay/(float)maxMP)) : mpSpentToDisplay) * Constants.containerMultiplier + (int)Constants.mpAdjustDifference;
      barDecrement.transform.SetParent(mpBarContainer.transform, false);
      barDecrement.GetComponent<BarDecrement>().width = mpSpentWidth;
      barDecrement.GetComponent<BarDecrement>().type = "mp";
    }
  }

  public void BreakOutOfIce() {
    isFrozen = false;
    anim.enabled = true;
    Destroy(GetComponent<PolygonCollider2D>());
    heroCollider.enabled = true;

    // Removes constraints so hero can move again
    body.constraints = RigidbodyConstraints2D.FreezeRotation;

    string iceEffectKey = currentIceEffect.consumableKey;

    UpdateEffectValues(iceEffectKey, false);
    consumables.Remove(consumables.FirstOrDefault(currCons => currCons.key == iceEffectKey));
    InGame.instance.UpdateEffectWheel();

    currentIceEffect = null;
    currentIceCrack = null;
  }

  public void CheckLevel() {
    if (exp >= next) {
      InGame.instance.ToggleSoundtrack(isPaused: false);
      LevelUp();
    }
  }

  public void LevelUp() {
    playerLevel++;
    SetupStatsByLevel();
    InGame.instance.PlaySound(Helpers.GetOrException(Sounds.notificationSounds, "levelup"), transform.position);
    InGame.instance.fanfareCanvas.SetActive(true);
    SetPauseCase("level-up");
    InGame.instance.fanfareCanvas.GetComponent<FanfareCanvas>().ShowLevelUp();
  }

  public void GetRelic() {
    InGame.instance.ToggleSoundtrack(isPaused: false);
    InGame.instance.PlaySound(Helpers.GetOrException(Sounds.notificationSounds, "levelup"), transform.position);
    InGame.instance.fanfareCanvas.SetActive(true);
    SetPauseCase("got-relic");
    InGame.instance.fanfareCanvas.GetComponent<FanfareCanvas>().ShowGetRelic();
  }

  public void PlayerDeath() {
    SetPauseCase("death");
    InGame.instance.fadeOutCanvas.SetActive(true);
    InGame.instance.StartFadeOutAndPause();
  }

  public void SetPauseCase(string newPauseCase) {
    pauseCase = newPauseCase;
    Time.timeScale = 0;
  }

  public void UpdateGold(int amount) {
    gold += amount;
  }

  public void ClearPauseCase(bool resumeSoundtrack = false, bool waitIfLevelingUp = false) {
    // simple sound to indicate an item was obtained, even if it's a relic
    if (pauseCase == "got-relic") {
      InGame.instance.PlaySound(Helpers.GetOrException(Sounds.itemPickSounds, "normal"), transform.position);
    }

    pauseCase = "";
    Time.timeScale = 1;

    if (resumeSoundtrack) {
      InGame.instance.ToggleSoundtrack(isPaused: true, restart: false, wait: waitIfLevelingUp);
    }
  }

  public void SetAction(string action) {
    InGame.instance.actionCanvas.GetComponent<ActionCanvas>().SetAction(action);
  }

  public bool SatisfiesCondition(Condition nodeCondition)
  {
    switch (nodeCondition.conditionCheck)
    {
      case "items": // checks for which items (and how many of each) the player has
        string[] itemsToCheck = nodeCondition.conditionValue.Split(',');

        return Helpers.HasAll(items, itemsToCheck);
      case "money": // checks if the player has a specified amount of money
        int moneyValue;

        if (int.TryParse(nodeCondition.conditionValue, out moneyValue))
        {
          return gold >= moneyValue;
        }
        else
        {
          return false;
        }
      case "resources": // checks if the player has both specified items and money. Works by checking for a single "money-<amount>" condition
        string[] resourcesToCheck = nodeCondition.conditionValue.Split(',');
        string[] itemsFromResources = resourcesToCheck.Where(currResource => !currResource.Contains("money")).ToArray();
        int moneyFromResources = int.Parse(resourcesToCheck.FirstOrDefault(currResource => currResource.Contains("money")).Split('-')[1]);

        return Helpers.HasAll(items, itemsFromResources) && gold >= moneyFromResources;
      default:
        Debug.Log("Returning false for unknown case: check=" + nodeCondition.conditionCheck + ", value=" + nodeCondition.conditionValue);
        return false;
    }
  }

  public void ModifyCanvasesOnChatOpen() {
    // closes the action canvas when the chat canvas activates
    InGame.instance.actionCanvas.SetActive(false);

    // return the info canvas to its left alignment regardless of if it's displaying
    InGame.instance.infoCanvas.GetComponent<InfoCanvas>().AlignLeft();

    // resets the action canvas so when the chat closes and it should show again, it won't show at full width
    InGame.instance.actionCanvas.GetComponent<ActionCanvas>().ClearAction();

    InGame.instance.chatCanvas.SetActive(true);
  }

  public MessageLine[] GetMessageLines(string locationKey, string index) {
    return Helpers.GetOrException(Helpers.GetOrException(Message.messages, locationKey), index);
  }

  public void ReadSign() {
    string[] messageKeys = new string[] {};
    string originator = "";

    if (nearbyInteractableObject.name.Contains("Sign")) {
      messageKeys = nearbyInteractableObject.GetComponent<Sign>().id.Split("-");
      originator = "Sign";
    } // TODO: Add more message originators here (e.g. Paper, Label, etc.)

    ChatCanvas chatCanvasScript = InGame.instance.chatCanvas.GetComponent<ChatCanvas>();

    chatCanvasScript.messageLines = GetMessageLines(locationKey: messageKeys[0], index: messageKeys[1]);
    chatCanvasScript.messageOriginator = originator;

    ModifyCanvasesOnChatOpen();

    isReading = true;
    chatCanvasScript.StartMessage();
  }

  public ChatLine[] GetChatLines(string npcKey, string nodeKey) {
    ChatNode currentNode = Helpers.GetOrException(Helpers.GetOrException(Chat.chatNodes, npcKey), nodeKey);

    if (currentNode.nodeCondition.conditionCheck == "") {
      UpdateChatNode(npcKey, nodeKey);
      return currentNode.nodeLines;
    } else {
      if (SatisfiesCondition(currentNode.nodeCondition)) {
        UpdateChatNode(npcKey, nodeKey);
        return currentNode.nodeLines;
      } else {
        return GetChatLines(npcKey, currentNode.fallbackNode);
      }
    }
  }

  // TODO: player and/or NPC should change their current sprite to the appropriate emotion sprite
  public void OpenChat() {
    NPC currentNPC = NPCnearby.GetComponent<NPC>();
    string npcKey = currentNPC.key;
    currentNPC.DecideFlip(transform.position);
    ChatCanvas chatCanvasScript = InGame.instance.chatCanvas.GetComponent<ChatCanvas>();

    string currentNode = Helpers.GetOrException(npcNodes, npcKey);
    chatCanvasScript.chatLines = GetChatLines(npcKey, currentNode);
    chatCanvasScript.startingNPC = NPCnearby;
    chatCanvasScript.currentNode = currentNode;
    chatCanvasScript.nextNode = Helpers.GetOrException(Helpers.GetOrException(Chat.chatNodes, npcKey), Helpers.GetOrException(npcNodes, npcKey)).nextNode;

    ModifyCanvasesOnChatOpen();

    isOnChat = true;
    chatCanvasScript.StartChat();
  }

  // TODO: other properties, such as changing the emotion sprites, should be done inside below
  public void CloseChat() {
    InGame.instance.CloseChat();
    isOnChat = false;
    proximityCheckScript.DecideActionShow();
  }

  public void UpdateChatNode(string npcKey, string newNodeKey) {
    npcNodes[npcKey] = newNodeKey;
  }

  public void ShowClosingChat(string vendor, string closingMessage) {
    UpdateChatNode(vendor, closingMessage);
    OpenChat();
  }

  public void FinishActionFromWallBump(int wallSide) {
    isJumping = false;
    isDropKicking = false;
    isFalling = true;
    Bump(bumpX: -wallSide * heroWidth / 4, specificBlockDirection: wallSide > 0 ? "right" : "left");
  }

  public void KeepGroundType() {
    tempGroundType = groundType == "level" ? "" : groundType;
  }

  // TODO: consider if this function has any more usefulness
  public float GroundFallDistance() {
    Vector2 fallCast = new Vector2(transform.position.x, transform.position.y);
    // TODO: consider the tradeoffs of using an infinite downward raycast
    RaycastHit2D fallRayCast = Physics2D.Raycast(fallCast, Vector2.down, Mathf.Infinity);

    // DEBUG for FALLING: draws the cast to seek fallable objects
    Debug.DrawRay(fallCast, Vector2.down.normalized * Mathf.Infinity, Helpers.GetOrException(Colors.raycastColors, "search"));

    // TODO: Consider if at any point it could be necessary to add walls
    if (fallRayCast.collider && Helpers.IsValueInArray(Constants.landingObjects, fallRayCast.collider.tag)) {
      return fallRayCast.distance;
    }

    return 0;
  }

  public void ChangeArrowContainerSprite(bool clear = false) {
    transform.Find("ArrowContainer").GetComponent<SpriteRenderer>().sprite = clear ? null : Helpers.GetOrException(Sprites.arrows, projectileEquipment);
  }

  public void FinishSlam() {
    isSlammed = false;
    isFallingSlammed = true;

    if (currentHP == 0) {
      isDead = 1;
    }
  }

  public void StartSlamRecover() {
    isRecoveringFromSlam = true;
  }

  public void FinishSlamRecover() {
    isFallingSlammed = false;
    isRecoveringFromSlam = false;
  }

  public void PlayConsumptionSound(string item) {
    InGame.instance.PlaySound(Helpers.GetOrException(Sounds.specificConsumableSounds, item), transform.position);
  }
}
