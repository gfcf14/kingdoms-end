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
  void Start() {}

  void Update() {}
}
