using System.Collections.Generic;
using UnityEngine;

public class Colors
{
  public static Dictionary<string, Color> elementResistancesColors = new() {
    {"fire", new Color(0.9f, 0, 0)},
    {"poison", new Color(0.7f, 0.86f, 0.19f)}
  };

  public static Dictionary<string, Color> statusColors = new() {
    {"burned", new Color(0.3f, 0.3f, 0.3f)},
    {"frozen", new Color(0, 1, 1)},
    {"normal", new Color(1, 1, 1)},
    {"poisoned", new Color(0.4f, 0, 0.4f)}
  };

  public static Dictionary<string, Color> pauseStatsColors = new() {
    {"higher", new Color(0, 1, 0)},
    {"lower", new Color(1, 0, 0)}
  };

  public static Color pauseBackground = new Color(20f / 255f, 44f / 255f, 36f / 255f);
  public static Color hpDecrement = new Color(1, 0, 0);
  public static Color barHPAbove40 = new Color(25f / 255f, 159f / 255f, 19f / 255f);
  public static Color barHPAbove20 = new Color(197f / 255f, 214f / 255f, 94f / 255f);
  public static Color barHPBelow20 = new Color(173f / 255f, 45f / 255f, 51f / 255f);

  public static Color miniHPFull = new Color(1, 1, 1);
  public static Color miniHPNotFull = new Color(195f / 255f, 200f / 255f, 150f / 255f);
  public static Color miniHPBelow20 = new Color(165f / 255f, 100f / 255f, 115f / 255f);

  public static Color criticalColorBottom = new Color(1, 0, 0);
  public static Color criticalColorOutline = new Color(1, 1, 1);
  public static Color criticalColorTop = new Color(0, 0, 0);
  public static Color effect = new Color(0, 192f / 255f, 1);
  public static Color ailment = new Color(0.75f, 0.25f, 1);
  public static Color normalUI = new Color(1, 1, 1, 1);
  public static Color transparent = new Color(0, 0, 0, 0);

  public static Dictionary<string, Color> vaseColors = new() {
    {"gold", new Color(1, 1, 0.5f)},
    {"bronze", new Color(0.31f, 0.2f, 0.08f)},
    {"brass", new Color(0.88f, 0.76f, 0.43f)},
    {"silver", new Color(0.75f, 0.75f, 0.75f)}
  };

  public static Dictionary<string, Color> chestColors = new() {
    {"brown", new Color(148f/255f, 107f/255f, 80f/255f)},
    {"green", new Color(47f/255f, 141f/255f, 69f/255f)},
    {"blue", new Color(0, 89f/255f, 155f/255f)},
    {"purple", new Color(121f/255f, 89f/255f, 183f/255f)},
    {"red", new Color(158f/255f, 31f/255f, 45f/255f)},
    {"cyan", new Color(1f/255f, 139f/255f, 252f/255f)},
    {"ash", new Color(104f/255f, 100f/255f, 126f/255f)},
    {"ruby", new Color(237f/255f, 73f/255f, 78f/255f)},
    {"sapphire", new Color(28f/255f, 187f/255f, 1)},
    {"opal", new Color(250f/255f, 172f/255f, 15f/255f)},
    {"rock", new Color(50f/255f, 50f/255f, 50f/255f)},
    {"emerald", new Color(28f/255f, 208f/255f, 2f/255f)}
    // {"", new Color()}
  };

  public static Dictionary<string, Color> chestFrameColors = new() {
    {"bronze", new Color(1, 158f/255f, 62f/255f)},
    {"gold", new Color(1, 238f/255f, 51f/255f)}
  };

  public static Dictionary<string, Color> heroCastColors = new() {
    {"chat", new Color(0, 90f/255f, 43f/255f)}
  };

  public static Dictionary<string, Color> raycastColors = new() {
    {"defense", new Color(0, 0, 192f/255f, 1)},
    {"edge", new Color(0, 0, 0, 1)},
    {"jump", new Color(0.75f, 0.75f, 1, 1)},
    {"player", new Color(1, 0.5f, 0, 1)},
    {"search", new Color(0.5f, 0.5f, 0.5f, 1)},
    {"vx", new Color(0, 0, 1, 1)},
    {"vy", new Color(1, 0, 0, 1)},
    {"vxy", new Color(1, 0, 1, 1)}
  };

  public static Dictionary<string, Color> wingsColors = new() {
    {"calderas", new Color(150/255f, 150/255f, 90/255f, 1)},
    {"desert", new Color(255/255f, 90/255f, 0/255f, 1)},
    {"forest", new Color(120/255f, 160/255f, 70/255f, 1)},
    {"glaciers", new Color(50/255f, 150/255f, 200/255f, 1)},
    {"hellscape", new Color(255/255f, 130/255f, 220/255f, 1)},
    {"meadows", new Color(25/255f, 180/255f, 160/255f, 1)},
    {"meadows-fortress", new Color(25/255f, 180/255f, 160/255f, 1)},
    {"mountains", new Color(220/255f, 130/255f, 255/255f, 1)},
    {"oceans", new Color(40/255f, 130/255f, 180/255f, 1)},
    {"ruins", new Color(170/255f, 130/255f, 160/255f, 1)},
    {"seaside", new Color(190/255f, 90/255f, 255/255f, 1)},
    {"skyway", new Color(120/255f, 255/255f, 255/255f, 1)},
    {"swamps", new Color(180/255f, 160/255f, 130/255f, 1)},
    {"underground", new Color(160/255f, 200/255f, 170/255f, 1)},
    {"wasteland", new Color(0/255f, 190/255f, 255/255f, 1)}
  };

  public static Dictionary<string, Color> variableColors = new() {
    {"calderas", new Color(167/255f, 167/255f, 61/255f, 1)},        // #A7A73D
    {"desert", new Color(255/255f, 61/255f, 0/255f, 1)},            // #FF3D00
    {"forest", new Color(114/255f, 184/255f, 28/255f, 1)},          // #72B81C
    {"glaciers", new Color(0/255f, 167/255f, 254/255f, 1)},         // #00A7FE
    {"hellscape", new Color(255/255f, 132/255f, 255/255f, 1)},      // #FF84FF
    {"meadows", new Color(0/255f, 219/255f, 184/255f, 1)},          // #00DBB8
    {"meadows-fortress", new Color(0/255f, 219/255f, 184/255f, 1)}, // #00DBB8
    {"mountains", new Color(255/255f, 132/255f, 255/255f, 1)},      // #FF84FF
    {"oceans", new Color(0/255f, 132/255f, 219/255f, 1)},           // #0084DB
    {"ruins", new Color(201/255f, 132/255f, 184/255f, 1)},          // #C984B8
    {"seaside", new Color(236/255f, 61/255f, 255/255f, 1)},         // #EC3DFF
    {"skyway", new Color(114/255f, 255/255f, 255/255f, 1)},         // #72FFFF
    {"swamps", new Color(219/255f, 184/255f, 132/255f, 1)},         // #DBB884
    {"underground", new Color(184/255f, 254/255f, 201/255f, 1)},    // #B8FEC9
    {"wasteland", new Color(0/255f, 236/255f, 255/255f, 1)}         // #00ECFF
  };

  public static Dictionary<string, Color> uiColors = new() {
    {"green", new Color(0, 1, 0, 1)},
    {"red", new Color(1, 0, 0, 1)},
    {"white", new Color(1, 1, 1, 1)}
  };

  public static Dictionary<string, Color> runeOutlineColors = new() {
    {"abdunn", new Color(141/255f, 0, 132/255f)},
    {"astras", new Color(1, 118/255f, 0)},
    {"communis", new Color(0, 1, 1)},
    {"crux", new Color(1, 1, 0)},
    {"darseeth", new Color(0, 130/255f, 1)},
    {"karthos", new Color(1, 189/255f, 0)},
    {"rosolis", new Color(0, 0, 1)},
    {"seryn", new Color(1, 0, 0)},
    {"terras", new Color(0, 152/255f, 0)},
    {"tymerin", new Color(152/255f, 244/255f, 0)},
    {"unithr", new Color(125/255f, 64/255f, 1/255f)},
    {"verdun", new Color(0, 1, 0)}
  };

  public static Dictionary<string, Color> shopButtonColors = new() {
    {"highlighted", new Color(49/255f, 124/255f, 52/255f)},
    {"unselected", new Color(0, 0, 0, 0)}
  };

  public static Dictionary<string, Color> pulseEffectColors = new() {
    {"air", new Color(124/255f, 252/255f, 0/255f, 1f)},
    {"dark", new Color(61/255f, 61/255f, 61/255f, 1f)},
    {"earth", new Color(137/255f, 67/255f, 17/255f, 1f)},
    {"fire", new Color(255/255f, 69/255f, 0/255f, 1f)},
    {"ice", new Color(0/255f, 255/255f, 255/255f, 1f)},
    {"light", new Color(196/255f, 196/255f, 196/255f, 1f)},
    {"lightning", new Color(255/255f, 215/255f, 0/255f, 1f)},
    {"speed", new Color(0, 0, 1, 1f)},
    {"water", new Color(30/255f, 144/255f, 255/255f, 1f)}
  };

  public static Dictionary<string, Color> effectWheelColors = new() {
    {"air-1", new Color(0.486f, 0.988f, 0.000f)}, // #7cfc00
    {"air-2", new Color(0.486f, 0.988f, 0.000f)}, 
    {"air-3", new Color(0.486f, 0.988f, 0.000f)},
    {"air-infusion", new Color(0.486f, 0.988f, 0.000f)},
    {"critical-flask", new Color(1.000f, 0.502f, 0.000f)}, // #ff8000
    {"dark-1", new Color(0.251f, 0.251f, 0.251f)}, // #404040
    {"dark-2", new Color(0.251f, 0.251f, 0.251f)},
    {"dark-3", new Color(0.251f, 0.251f, 0.251f)},
    {"dark-infusion", new Color(0.251f, 0.251f, 0.251f)},
    {"earth-1", new Color(0.545f, 0.271f, 0.075f)}, // #8b4513
    {"earth-2", new Color(0.545f, 0.271f, 0.075f)},
    {"earth-3", new Color(0.545f, 0.271f, 0.075f)},
    {"earth-infusion", new Color(0.545f, 0.271f, 0.075f)},
    {"fire-1", new Color(1.000f, 0.271f, 0.000f)}, // #ff4500
    {"fire-2", new Color(1.000f, 0.271f, 0.000f)},
    {"fire-3", new Color(1.000f, 0.271f, 0.000f)},
    {"fire-infusion", new Color(1.000f, 0.271f, 0.000f)},
    {"ice-1", new Color(0.000f, 1.000f, 1.000f)}, // #00ffff
    {"ice-2", new Color(0.000f, 1.000f, 1.000f)},
    {"ice-3", new Color(0.000f, 1.000f, 1.000f)},
    {"ice-infusion", new Color(0.000f, 1.000f, 1.000f)},
    {"light-1", new Color(0.753f, 0.753f, 0.753f)}, // #c0c0c0
    {"light-2", new Color(0.753f, 0.753f, 0.753f)},
    {"light-3", new Color(0.753f, 0.753f, 0.753f)},
    {"light-infusion", new Color(0.753f, 0.753f, 0.753f)},
    {"lightning-1", new Color(1.000f, 0.843f, 0.000f)}, // #ffd700
    {"lightning-2", new Color(1.000f, 0.843f, 0.000f)},
    {"lightning-3", new Color(1.000f, 0.843f, 0.000f)},
    {"lightning-infusion", new Color(1.000f, 0.843f, 0.000f)},
    {"luck-flask", new Color(0.000f, 0.882f, 0.196f)}, // #00e162
    {"speed-potion", new Color(0.000f, 0.000f, 1.000f)}, // #0000ff
    {"stamina-flask", new Color(0.769f, 0.769f, 0.769f)}, // #c4c4c4
    {"strength-flask", new Color(0.937f, 0.749f, 0.016f)}, // #efbf04
    {"water-1", new Color(0.118f, 0.565f, 1.000f)}, // #1e90ff
    {"water-2", new Color(0.118f, 0.565f, 1.000f)},
    {"water-3", new Color(0.118f, 0.565f, 1.000f)},
    {"water-infusion", new Color(0.118f, 0.565f, 1.000f)}
  };
}
