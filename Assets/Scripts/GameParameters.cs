using UnityEngine;

 public static class GameParameters //: MonoBehaviour is not a static class, so not possible
 {
     public static int GameDurationInSeconds = 10; 
     
     public static float CorgiMoveSpeed = 6f;
     public static float CorgiDrunkSeconds = 4f;
     public static int CorgiMinimumRandomMoveLength = 60;
     public static int CorgiMaximumRandomMoveLength = 240;
     
     public static float PoopSecondsOnScreen = 4f;
     
     public static float BeerSecondsOnScreen = 7f;
     public static float BeerMinimumSecondsToWait = 1f;
     public static float BeerMaximumSecondsToWait = 3f;
     public static float BeerPulseAmount = 0.4f;
     public static float BeerPulseSpeed = 5f;
     
     public static float BoneSecondsOnScreen = 3f;
     public static float BoneMinimumSecondsToWait = .1f;
     public static float BoneMaximumSecondsToWait = .5f;
     public static float BoneWaggleAngle = 45f;
     public static float BoneWaggleSpeed = 1f;
     
     public static float PillSecondsOnScreen = 5f;
     public static float PillMinimumSecondsToWait = 3f;
     public static float PillMaximumSecondsToWait = 6f;
     public static float PillSpinDegreesPerSecond = 360f;
     
     public static float WaterBowlSecondsOnScreen = 0.5f;
     public static float WaterMinimumSecondsToWait = 3f;
     public static float WaterMaximumSecondsToWait = 6f;

     public static float MoonshineSecondsOnScreen = 5f;
     public static float MoonshineMinimumSecondsToWait = 0.5f;
     public static float MoonshineMaximumSecondsToWait = 2f;
 }
