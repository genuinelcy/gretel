using RogueAction2D.Player;
using UnityEditor;
using UnityEngine;

namespace RogueAction2D.EditorTools
{
    public static class CreateTestPlayerMenu
    {
        [MenuItem("Tools/RogueAction2D/Create Test Player")]
        private static void CreateTestPlayer()
        {
            GameObject root = TestEntityFactory.CreatePlayer(Vector3.zero);
            Selection.activeGameObject = root;
        }
    }
}
