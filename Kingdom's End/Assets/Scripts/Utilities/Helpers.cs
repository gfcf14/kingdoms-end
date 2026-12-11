using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Helpers {
  public static int GetDamage(string weaponWielded) {
    if (IsValueInArray(Constants.enemyProjectiles, weaponWielded)) {
      return GetOrException(Objects.projectileDamages, weaponWielded);
    }

    return (int)GetOrException(Objects.regularItems, weaponWielded).effects.atk;
  }

  public static bool IsNonBouncingThrowable(string type) {
    return IsValueInArray(Constants.nonBouncingThrowables.Concat(Constants.nonBouncingProjectiles).ToArray(), type);
  }

  public static bool IsSmallRotatingThrowable(string type) {
    return IsValueInArray(Constants.smallRotatingThrowables, type);
  }

  public static bool IsUsableItem(string type, bool shouldDisable = false) {
    if (shouldDisable) return false;

    return IsValueInArray(Constants.usableItemTypes, type);
  }

  public static Color GetColorFromResistances(string[] elementResistances) {
    int resistancesLength = elementResistances.Length;

    if (resistancesLength == 0) {
      return Color.white;
    }

    float r = 0;
    float g = 0;
    float b = 0;

    foreach (string currentElementResistance in elementResistances) {
      r += GetOrException(Colors.elementResistancesColors, currentElementResistance).r;
      g += GetOrException(Colors.elementResistancesColors, currentElementResistance).g;
      b += GetOrException(Colors.elementResistancesColors, currentElementResistance).b;
    }

    return new Color(r / resistancesLength, g / resistancesLength, b / resistancesLength);
  }

  public static void TogglePause(bool pauseState, GameObject pauseCanvas) {
    if (pauseState) {
      Time.timeScale = 0;
      pauseCanvas.SetActive(pauseState);
    } else {
      pauseCanvas.GetComponent<Animator>().Play("pause-fade-out");
    }
  }

  public static void FocusUIElement(GameObject element) {
    Pause.eventSystem.SetSelectedGameObject(element, new BaseEventData(Pause.eventSystem));
  }

  public static List<Item> GetSpecificItemList(string[] includedTypes, List<Item> itemsList, bool canUnequip = false, string equipmentType = "") {
    string types = String.Join(",", includedTypes);
    List<Item> specificItems = new List<Item>();

    if (canUnequip) {
      specificItems.Add(new Item("unequip|" + equipmentType, 0));
    }

    foreach (Item currItem in itemsList) {
      if (IsValueInArray(includedTypes, GetOrException(Objects.regularItems, currItem.key).type)) {
        specificItems.Add(currItem);
      }
    }

    return specificItems;
  }

  public static bool HasProjectilesForWeapon(string weapon, List<Item> list) {
    string[] availableProjectiles = GetOrException(Objects.itemProjectiles, weapon);
    string[] keyList = list.Select(item => item.key).ToArray();

    return availableProjectiles.Any(projectile => keyList.Contains(projectile));
  }

  public static Item GetItemFromList(List<Item> itemList, string key) {
    return itemList.Find(currItem => currItem.key == key);
  }

  public static int GetItemIndex(List<Item> itemList, string key) {
    return itemList.FindIndex(currItem => currItem.key == key);
  }

  public static string GetRegularItemKeyByName(string name) {
    return Objects.regularItems.FirstOrDefault(currEntry => currEntry.Value.name == name).Key;
  }

  public static bool IsValueInArray(string[] arr, string val) {
    return System.Array.IndexOf(arr, val) != -1;
  }
  public static bool IsValueInArray(int[] arr, int val) {
    return System.Array.IndexOf(arr, val) != -1;
  }

  public static int ValueFrequencyInArray(string[] arr, string val) {
    int i = 0;
    int totalTimes = 0;
    foreach (string currentVal in arr) {
      if (currentVal != "") {
        if (currentVal == val) {
          totalTimes++;
        }
      }

      i++;
    }

    return totalTimes;
  }

  public static bool IsOnItemContainerState(string[] containerStates, string currentState) {
    return IsValueInArray(containerStates, currentState);
  }

  public static bool IsCritical(float rate) {
    float randomOutcome = UnityEngine.Random.Range(0.0f, 1.0f);
    return randomOutcome <= rate;
  }

  public static bool ExceedsTime(float start, float limit) {
    return Time.time * 1000 > start + limit;
  }

  public static bool ExceedsUnscaledTime(float start, float limit) {
    return Time.unscaledTime * 1000 > start + limit;
}

  public static int ChildCountWithTag(Transform tr, string tag, bool checkInactive = false) {
    int count = 0;
    Transform [] trs = tr.GetComponentsInChildren<Transform>(checkInactive);
    foreach(Transform t in trs) {
      if(t.gameObject.CompareTag(tag) == true) { count++; }
    }
    return count;
  }

  public static bool IsBottomCollision(float topObject, float bottomObject) {
    Debug.Log(topObject + " VS " + bottomObject);
    return topObject > bottomObject;
  }

  public static string GetRandomItemFromGroup(string[] itemGroup) {
    return itemGroup[UnityEngine.Random.Range(0, itemGroup.Length)];
  }

  // TODO: consider how to consolidate this with GetRandomItemFromGroup
  public static Sprite GetRandomSpriteFromGroup(Sprite[] itemGroup) {
    return itemGroup[UnityEngine.Random.Range(0, itemGroup.Length)];
  }

  public static AudioClip GetRandomClipFromGroup(AudioClip[] audioclipGroup) {
    // if (audioclipGroup.Length == 1) {
    //   return audioclipGroup[0];
    // }

    return audioclipGroup[UnityEngine.Random.Range(0, audioclipGroup.Length)];
  }

  public static string GetLevelString(int level) {
    return level >= 51 ? "high" : (level >= 21 ? "mid" : "low");
  }

  public static string GetDroppableItem(string key, int level, float playerLuck) {
    string enemyLevel = GetLevelString(level);
    ProbabilityItem[] itemProbabilities = GetOrException(GetOrException(Objects.enemyDroppables, key), enemyLevel);

    float roll = UnityEngine.Random.Range(0f, 100f);

    // adds player luck to ensure it affects probability outcome
    roll += playerLuck * 100f;

    // if due to adding playerLuck the probability exceeds 100% then use that limit
    roll = Mathf.Min(roll, 100f);

    float cumulativeProbability = 0f;
    ProbabilityItem selectedItem = null;

    // loops through all ProbabilityItems in values by level in order (e.g. 50, 30, 12, 8) until its accumulation exceeds it
    // which then implies that's the value obtained
    foreach (ProbabilityItem item in itemProbabilities) {
      cumulativeProbability += item.probability;

      if (roll <= cumulativeProbability) {
        selectedItem = item;
        break;
      }
    }

    // Safety check in case the probabilities don't total 100.
    if (selectedItem == null) selectedItem = itemProbabilities.Last();
    string randomItemKey = selectedItem.key;

    bool isRare = selectedItem.probability <= 10;
    string rarity = randomItemKey.Contains("money") || IsValueInArray(Constants.moneyItemKeys, randomItemKey) ? "money" : (isRare ? "rare" : "normal");

    // if the item is from a group, it needs to be recalculated
    if (Helpers.IsValueInArray(Constants.recalculatableItemKeys, randomItemKey)) {
      return GetRandomItemFromGroup(GetOrException(Objects.itemGroups, randomItemKey)) + "|" + rarity;
    }

    return randomItemKey + "|" + rarity;
  }

  public static string PascalToKebab(string input) {
    return string.Concat(input.Select((x, i) => i > 0 && char.IsUpper(x) ? "-" + char.ToLower(x) : x.ToString())).ToLower();
  }

  // splits the input by '-', capitalizes the first letter of each word, then joins them by a space
  public static string KebabToCharacter(string input) {
    return string.Join(" ", input.Split('-').Select(word => char.ToUpper(word[0]) + word.Substring(1)));
  }

  public static string KebabToObject(string input) {
    return string.Concat(input.Split('-').Select(word => char.ToUpper(word[0]) + word.Substring(1)));
  }

  public static bool HasItem(List<Item> items, string key) {
    Item itemFound = Helpers.GetItemFromList(items, key);

    return itemFound != null;
  }

  // each item to check should be split by @. If resulting array only has one element, only one of that item is expected
  public static bool HasAll(List<Item> items, string[] itemsToCheck) {
    return itemsToCheck.All(key => items.Any(item => {
      string[] itemAndCount = key.Split('@');

      if (itemAndCount.Length == 1) return item.key == key;

      return HasAmount(items, itemAndCount[0], int.Parse(itemAndCount[1]));
    }));
  }

  public static bool HasAmount(List<Item> items, string key, int amount) {
    Item itemInList = items.FirstOrDefault(currItem => currItem.key == key);

    if (itemInList != null) {
      return itemInList.amount >= amount;
    }

    return false;
  }

  public static string GetThrowableSoundType(string itemType) {
    // TODO: include any other non-collidable throwables (e.g. ones that should explode on contact)
    if (itemType == "bomb") {
      return "";
    }

    RegularItem throwableItem = GetOrException(Objects.regularItems, itemType);

    // TODO: account for throwable-double items which do not slash (e.g. king-bone)
    if (throwableItem.type == "throwable-double") {
      return "throwable-double-large";
    }

    // TODO: expand if and when more throwable foods (particularly that are not fruit) are added
    if (throwableItem.type == "throwable-food") {
      return "throwable-fruit";
    }

    return "throwable-" + (Helpers.IsValueInArray(Constants.smallThrowables, itemType) ? "small" : "middle");
  }

  public static int GetCharacterDisplayWidth(char c) {
    foreach (string key in Objects.characterWidths.Keys) {
      if (key.Contains(c)) {
        return GetOrException(Objects.characterWidths, key);
      }
    }

    return 0;
  }

  public static int GetTextDisplayWidth(string text) {
    int textDisplayWidth = 0;

    for (int i = 0; i < text.Length; i++) {
      textDisplayWidth += GetCharacterDisplayWidth(text[i]);
    }

    return textDisplayWidth;
  }

  public static string GetMaterial(string material, string tileName = null) {
    switch (material) {
      case "meadows":
        return "grass";
      case "details":
        return "";
      case "house":
        return "tile";
      default:
        if (tileName != null) {
          Debug.Log("Material (" + material + ") not accounted for, using tile " + tileName);
        }
        return null;
    }
  }

  // gets tile index based on name passed
  public static int GetTileIndex(string tileName = null) {
    if (tileName == null) {
      return -1;
    }

    return int.Parse(tileName.Split('_')[1]);
  }

  // recursive function to get exp for levels between 21 and 40
  public static int GetEXP2140(int level) {
    if (level == 20) {
      return 10450;
    }

    return 200 * (level - 20) + 1000 + GetEXP2140(--level);
  }

  // recursive function to get exp for levels between 41 and 60
  public static int GetEXP4160(int level) {
    if (level == 40) {
      return 92450;
    }

    return 400 * (level - 40) + 1000 + GetEXP4160(--level);
  }

  // recursive function to get exp for levels between 61 and 80
  public static int GetEXP6180(int level) {
    if (level == 60) {
      return 196450;
    }

    return 600 * (level - 60) + 1000 + GetEXP6180(--level);
  }

  // recursive function to get exp for levels between 81 and 90
  public static int GetEXP8190(int level) {
    return 15000 * (level - 80) + 342450;
  }

  // recursive function to get exp for levels between 91 and 100
  public static int GetEXP91100(int level) {
    return 20000 * (level - 90) + 492450;
  }

  // determines the next level exp amount following the formula: f(x) = 50x^2 - 50x
  public static int NextLevelEXP(int nextLevel) {
    if (nextLevel >= 1 && nextLevel <= 20) {
      return (25 * (int)Mathf.Pow(nextLevel, 2)) + (25 * nextLevel) - 50;
    } else if (nextLevel >= 21 && nextLevel <= 40) {
      return GetEXP2140(nextLevel);
    } else if (nextLevel >= 41 && nextLevel <= 60) {
      return GetEXP4160(nextLevel);
    } else if (nextLevel >= 61 && nextLevel <= 80) {
      return GetEXP6180(nextLevel);
    } else if (nextLevel >= 81 && nextLevel <= 90) {
      return GetEXP8190(nextLevel);
    } else if (nextLevel >= 91 && nextLevel <= 100) {
      return GetEXP91100(nextLevel);
    }

    return GameData.highestEXP;
  }

  public static float GetStatByLevel(string stat, int level) {
    switch(stat) {
      case "HP":
      case "MP":
        if (level == 100) {
          return GameData.highestHP;
        } else if (level < 20) {
          return GameData.baseHP + (5 * (level - 1));
        } else if (level < 50) {
          return 200 + (10 * (level - 20));
        } else if (level < 80) {
          return 500 + (50 * (level - 50));
        } else if (level < 90) {
          return 2000 + (100 * (level - 80));
        } else if (level >= 90) {
          return 3000 + (200 * (level - 90));
        }
      break;
      case "STR":
        if (level == 100) {
          return GameData.highestSTR;
        } else if (level < 35) {
          return GameData.baseSTR + (5 * (level - 1));
        } else if (level < 49) {
          return 180 + (10 * (level - 35));
        } else if (level < 80) {
          return 330 + (20 * (level - 49));
        } else if (level < 90) {
          return 950 + (45 * (level - 80));
        } else if (level >= 90) {
          return 1400 + (60 * (level - 90));
        }
      break;
      case "STA":
        if (level == 100) {
          return GameData.highestSTA;
        } else if (level < 8) {
          return GameData.baseSTA + (5 * (level - 1));
        } else if (level < 41) {
          return 60 + (20 * (level - 8));
        } else if (level < 80) {
          return 725 + (25 * (level - 41));
        } else if (level < 90) {
          return 1700 + (30 * (level - 80));
        } else if (level >= 90) {
          return 2000 + (50 * (level - 90));
        }
      break;
      case "CRI":
        if (level == 100) {
          return GameData.highestCRI;
        } else if (level < 10) {
          return GameData.baseCRI + (0.001f * (level - 1));
        } else if (level < 20) {
          return 0.04f + (0.002f * (level - 10));
        } else if (level < 81) {
          return 0.06f + (0.0025f * (level - 20));
        } else if (level < 90) {
          return 0.214f + (0.004f * (level - 81));
        } else if (level >= 90) {
          return 0.25f + (0.005f * (level - 90));
        }
      break;
      case "LCK":
        if (level == 100) {
          return GameData.highestLCK;
        } else if (level < 20) {
          return GameData.baseLCK + (0.0005f * (level - 1));
        } else if (level < 50) {
          return 0.035f + (0.002f * (level - 20));
        } else if (level < 80) {
          return 0.095f + (0.0025f * (level - 50));
        } else if (level < 90) {
          return 0.173f + (0.003f * (level - 81));
        } else if (level >= 90) {
          return 0.205f + (0.005f * (level - 91));
        }
      break;
    }

    return -1;
  }

  public static string TwoDecimalPlaces(float decimalValue, bool ignoreWhenWhole = false) {
    float rounded = Mathf.Round(decimalValue * 100f) / 100f;

    if (ignoreWhenWhole && Mathf.Approximately(rounded, Mathf.Round(rounded))) {
      return Mathf.RoundToInt(rounded).ToString();
    }

    return rounded.ToString("0.00");
  }

  public static string TwoDecimalPlaces(float? decimalValue, bool ignoreWhenWhole = false) {
    if (ignoreWhenWhole && (decimalValue == (int)decimalValue)) {
      return ((int) decimalValue).ToString();
    }
    return String.Format("{0:0.00}", decimalValue);
  }

  public static int GetStatsOnEnemyLevel(int stat, int level) {
    return stat * level;
    // TODO: consider how the stats would be decided for higher levels, but for low levels this formula is too much
    // return stat * level * 2;
  }

  public static float GetStatsOnEnemyLevel(float stat, int level) {
    return stat * level;
    // TODO: consider how the stats would be decided for higher levels, but for low levels this formula is too much
    // return stat * level * 2;
  }

  public static int GetEnemyEXP(int heroLevel, int enemyLevel, int baseExp) {
    int equalLevelExp = (int)(baseExp * GameData.enemyEXPValues[(int)Mathf.Floor(heroLevel / 10)]);

    if (heroLevel == enemyLevel) {
      return equalLevelExp;
    }

    if (heroLevel > enemyLevel) {
      if (heroLevel - enemyLevel >= 5) {
        return 5;
      } else {
        return (int)(equalLevelExp * ((5 - (heroLevel - enemyLevel)) / 5f));
      }
    } else { // heroLevel < enemyLevel
      if (enemyLevel - heroLevel >= 5) {
        return equalLevelExp * 2;
      } else {
        return (int)(equalLevelExp * (1 + ((enemyLevel - heroLevel) / 5f)));
      }
    }
  }

  public static bool IsPastPlayElapsedTime() {
    float elapsedTime =  Time.realtimeSinceStartup - GameObject.Find("MainOverlay").GetComponent<MainOverlay>().timeOnFade;

    return elapsedTime > Constants.minimumSoundPlayElapsedTime;
  }

  public static List<int> GenerateNumberList(int limit) {
    List<int> generatedList = new List<int>();

    for (int i = 0; i < limit; i++) {
      generatedList.Add(i);
    }

    return generatedList;
  }

  public static List<int> Shuffle(List<int> list) {
    System.Random rng = new System.Random();
    int n = list.Count;

    while (n > 1) {
      n--;
      int k = rng.Next(n + 1);
      int value = list[k];
      list[k] = list[n];
      list[n] = value;
    }

    return list;
  }

  public static bool IsBeyondOrUnderRange(float val, float limit) {
    return val > limit || val < -limit;
  }

  public static bool IsWithinRange(float val, float limit) {
    return val < limit && val > -limit;
  }

  public static bool RequiresProjectile(string itemType) {
    return Helpers.IsValueInArray(Constants.projectileHoldingWeaponTypes, itemType);
  }

  public static string GetGameTime(int currentTime) {
    // TO TEST: change this value to 1 so each hour is a second (default value: 60)
    int hourLength = 60;
    int noon = 12;

    int hours = currentTime / hourLength;
    int minutes = currentTime % hourLength;
    string meridiem = hours < noon ? "AM" : "PM";

    if (hours > noon) {
      hours = hours - noon;
    }

    if (hours == 0) {
      hours = 12;
    }

    return hours + ":" + (minutes < 10 ? "0" : "") + minutes + " " + meridiem;
  }

  public static GameObject FindChildWithNameContaining(Transform parent, string substring) {
    foreach (Transform child in parent) {
      if (child.name.Contains(substring)) {
        return child.gameObject;
      }
    }

    return null;
  }

  public static bool Intersects(Collider2D colliderToCheck, Collider2D colliderContaining) {
    Collider2D[] colliders = Physics2D.OverlapBoxAll(colliderToCheck.bounds.center, colliderToCheck.bounds.size, 0);

    foreach (Collider2D collider in colliders) {
      if (collider == colliderContaining) {
        return true; // The colliderToCheck is still overlapping with the target collider
      }
    }

    return false; // No overlap
  }

  public static TItem GetOrException<TKey, TItem>(Dictionary<TKey, TItem> dictionary, TKey key) {
    try{
      return dictionary[key];
    } catch (KeyNotFoundException e) {
      throw new KeyNotFoundException("The key '" + key.ToString() + "' was not found in the dictionary", e);
    }
  }

  public static Color HexToColor(string hex) {
    ColorUtility.TryParseHtmlString(hex, out var color);
    return color;
  }

  public static bool IsPlayingAnimation(Animator anim, string name) {
    AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
    return stateInfo.IsName(name);
  }

  public static bool IsAnyPlaying(Animator anim, string[] animationNames) {
    AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

    foreach (string animationName in animationNames) {
      if (stateInfo.IsName(animationName)) {
        return true;
      }
    }

    return false;
  }

  public static string Capitalize(string s) {
    return char.ToUpper(s[0]) + s.Substring(1);
  }

  public static void ChangeScene(string scene, Vector2 position, Vector2 cameraPosition) {
    InGame.instance.StopSoundtrack();
    InGame.instance.ClearPauseTimes();
    InGame.instance.globalGradients.canUpdateGradients = false;

    DataManager.instance.newCameraPosition = cameraPosition;
    DataManager.instance.playerPosition = position;

    // temporarily stores old area for use with transition
    string areaBeforeSceneChange = GameData.area;

    SceneManager.LoadScene(GetSceneNameFromArea(scene));

    // Forces player position change when coming into/leaving underground
    if (areaBeforeSceneChange == "underground") {
      string roomGroup = Hero.instance.currentRoom.transform.parent.name;

      if (!roomGroup.Contains("Intersections")) {
        Hero.instance.transform.position = position;
      }
    } else {
      Hero.instance.transform.position = position;
    }

    InGame.instance.actionCanvas.SetActive(false);
    Hero.instance.gameObject.transform.Find("ProximityCheck").gameObject.SetActive(false);
    GameData.area = scene;
    SetZoneByArea(scene);
  }

  public static void DestroyGameSingletons() {
    UnityEngine.Object.Destroy(InGame.instance.gameObject);
    UnityEngine.Object.Destroy(Hero.instance.gameObject);
  }

  public static void ClearDataManager() {
    DataManager.instance.newCameraPosition = null;
    DataManager.instance.playerPosition = null;
  }

  public static void SetZoneByArea(string newArea) {
    ZoneSpecs zoneForNewArea = GetOrException(Objects.zoneSpecs, GetOrException(Objects.materialsPerArea, newArea));

    GameData.playerJumpHeight = zoneForNewArea.jumpHeight;
    Hero.instance.jumpHeight = zoneForNewArea.jumpHeight;

    GameData.playerAnimationSpeed = zoneForNewArea.animSpeed;
    Hero.instance.anim.speed = zoneForNewArea.animSpeed;

    GameData.playerMovementSpeed = zoneForNewArea.moveSpeed;
    Hero.instance.moveSpeed = zoneForNewArea.moveSpeed;

    GameData.playerMovementFriction = zoneForNewArea.moveFriction;
    Hero.instance.moveFriction = zoneForNewArea.moveFriction;
  }
  public static Vector2 GetItemDimensions(string key) {
    Sprite currItem = GetOrException(Sprites.droppableSprites, key);

    Rect textureRect = currItem.textureRect;
    float pixelsPerUnit = currItem.pixelsPerUnit;

    float widthInUnits = textureRect.width / pixelsPerUnit;
    float heightInUnits = textureRect.height / pixelsPerUnit;
    return new Vector2(widthInUnits, heightInUnits);
  }

  public static string GetVendorByKey(string key) {
    return GetOrException(Objects.vendorNames, key);
  }

  public static AnimationClip GetResourceClip(AnimatorOverrideController resourceAoc, string key, string stateName) {
    string expectedAnimationOverrideState = $"{key}_{stateName}";
    AnimationClip resourceClip = resourceAoc[expectedAnimationOverrideState];

    if (resourceClip == null) {
      if (stateName == "death-by-poison" || stateName == "death-by-burning") {
        resourceClip = resourceAoc[$"{key}_death"];
      } else if (stateName == "air-death") {
        resourceClip = resourceAoc[$"{key}_fly-death"];
      } else if (stateName == "emerge-attack") {
        resourceClip = resourceAoc[$"{key}_fly-attack"];
      } else if (stateName == "fly-attack") {
        resourceClip = resourceAoc[$"{key}_attack"];
      } else if (stateName == "watch") {
        resourceClip = resourceAoc[$"{key}_idle"];
      } else if (stateName == "fly") {
        resourceClip = resourceAoc[$"{key}_charge"];
      }
    }

    return resourceClip;
  }

  public static string GetEffectType(string key) {
    if (IsValueInArray(Constants.statEffects, key)) return "stat";
    if (IsValueInArray(Constants.magicDamageEffects, key)) return "magic_damage";
    if (IsValueInArray(Constants.consumableEffects, key)) return "consumable";

    throw new KeyNotFoundException("The key '" + key.ToString() + "' is not a valid effect type", new Exception());
  }

  public static int DefineMagicLevel(int level) {
    if (level < 21) return 1;
    if (level < 51) return 2;

    return 3;
  }

  public static float GetOffensiveMultiplier(List<string> playerElements, string enemyElement) {
    if (playerElements == null || playerElements.Count == 0) return 1;

    float total = 0f;

    foreach (string element in playerElements) {
      total += GetElementMultiplier(element, enemyElement);
    }

    return total / playerElements.Count;
  }

  public static float GetDefensiveMultiplier(string enemyElement, List<string> playerElements) {
    if (playerElements == null || playerElements.Count == 0) return 1;

    float total = 0f;

    foreach (string element in playerElements) {
      total += GetElementMultiplier(enemyElement, element);
    }

    return total / playerElements.Count;
  }

  public static float GetElementMultiplier(string attacker, string defender) {
    // when neither the player nor enemy have elemental magic
    if (attacker == "normal" || defender == "normal") return 1f;

    int attackerIndex = Array.IndexOf(Constants.elementWheel, attacker);
    int defenderIndex = Array.IndexOf(Constants.elementWheel, defender);

    // when the elements of both is non-related (no beats or loses against)
    if (attackerIndex == -1 || defenderIndex == -1) return 1f;

    // attacker is strong against defender
    if ((attackerIndex + 1) % Constants.elementWheel.Length == defenderIndex) return 2f;

    // attacker is weak against defender
    if ((defenderIndex + 1) % Constants.elementWheel.Length == attackerIndex) return 0.5f;

    return 1f;
  }

  public static bool IsCurrentAnimation(Animator anim, string animationName, bool contains = false) {
    AnimatorClipInfo[] clipInfo = anim.GetCurrentAnimatorClipInfo(0);

    if (clipInfo.Length > 0) {
      string clipName = clipInfo[0].clip.name;

      if (contains) {
        return clipName.Contains(animationName);
      }

      return clipName.Equals(animationName);
    }

    return false;
  }

  // ensures the animator provided stops for the specified duration and calls a function at the end of that
  public static IEnumerator FreezeAnimation(Animator anim, float duration, Action callback = null, SpriteRenderer spriteRenderer = null) {
    Sprite frozenSprite = spriteRenderer != null ? spriteRenderer.sprite : null;
    float previousSpeed = anim.speed;
    bool previousEnabled = anim.enabled;

    anim.speed = 0f;
    if (spriteRenderer != null && frozenSprite != null) {
      spriteRenderer.sprite = frozenSprite;
    }
    anim.enabled = false;

    yield return new WaitForSeconds(duration);

    anim.speed = previousSpeed;
    anim.enabled = previousEnabled;
    callback?.Invoke();
  }

  public static string GetActionText(string action) {
    return action switch {
        "downstairs"  => "GO DOWN",
        "upstairs"    => "GO UP",
        _             => action.ToUpper()
    };
  }

  public static string GetPortalSound(string portalType) {
    if (portalType == "") return "";
    if (portalType == "gate") return "";

    if (portalType.Contains("stairs")) return "stairs";
    
    return portalType;
  }

  public static string GetSceneNameFromArea(string area) {
    return area switch {
      "calderas"         => "Calderas",
      "desert"           => "Desert",
      "forest"           => "Forest",
      "glaciers"         => "Glaciers",
      "hellscape"        => "Hellscape",
      "meadows"          => "Meadows",
      "meadows-fortress" => "MeadowsFortress",
      "mountains"        => "Mountains",
      "oceans"           => "Oceans",
      "ruins"            => "Ruins",
      "seaside"          => "Seaside",
      "skyway"           => "Skyway",
      "swamps"           => "Swamps",
      "underground"      => "Underground",
      "wasteland"        => "Wasteland",
      _                  => area
    };
  }
}
