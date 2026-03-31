using RogueAction2D.Progression;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RogueAction2D.Save
{
    [Serializable]
    public struct SerializableVector3
    {
        public float x;
        public float y;
        public float z;

        public SerializableVector3(Vector3 value)
        {
            x = value.x;
            y = value.y;
            z = value.z;
        }

        public Vector3 ToVector3()
        {
            return new Vector3(x, y, z);
        }
    }

    [Serializable]
    public sealed class SaveGameData
    {
        public string sceneName = string.Empty;
        public SerializableVector3 checkpointPosition;
        public int currentHealth = 5;
        public int maxHealth = 5;
        public PlayerAbilityState.AbilitySnapshot abilities;
        public List<string> clearedEncounterIds = new();
        public List<string> clearedGoalIds = new();
        public List<string> triggeredStoryBeatIds = new();
        public List<string> collectedItemIds = new();
        public long savedAtUnixMilliseconds;
    }
}
