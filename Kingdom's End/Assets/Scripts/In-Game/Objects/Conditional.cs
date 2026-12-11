using System;
using System.Collections.Generic;
using UnityEngine;

public class Conditional : MonoBehaviour {
  [SerializeField] public string conditionCode;
  [SerializeField] public bool hasMultipleStates = false;
  [NonSerialized] public bool conditionMet = false;
  void Awake() {
    // get area
    List<string> conditionList = Helpers.GetOrException(GameData.conditionsList, GameData.area);
    if (conditionList.Contains(conditionCode)) {
      conditionMet = true;

      if (!hasMultipleStates) {
        Destroy(gameObject);
      }
    }
  }

  public bool ConditionIsMet() {
    return conditionMet;
  }

  // TODO: this one implies conditions are always false and can only be set to true. Consider if any cases allow the opposite
  public void SetCondition() {
    List<string> conditionList = Helpers.GetOrException(GameData.conditionsList, GameData.area);
    conditionList.Add(conditionCode);
    conditionMet = true;
  }
  void Start() {}

  void Update() {}
}
