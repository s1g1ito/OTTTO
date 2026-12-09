using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MazeGenerator))]
[CanEditMultipleObjects]
public class MazeGeneratorEditor : Editor
{
    private void DrawFields(params string[] names)
    {
        foreach (string name in names)
        {
            SerializedProperty property = serializedObject.FindProperty(name);
            if (property != null) EditorGUILayout.PropertyField(property, true);
        }
    }

    private bool Fold(string key, string label, bool initial = false)
    {
        string id = "MazeGeneratorEditor." + key;
        bool value = EditorGUILayout.Foldout(SessionState.GetBool(id, initial), label, true);
        SessionState.SetBool(id, value);
        return value;
    }

    private void Section(string label, string toggle, params string[] fields)
    {
        SerializedProperty enabled = serializedObject.FindProperty(toggle);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.BeginHorizontal();
        bool open = Fold(toggle, label);
        EditorGUI.showMixedValue = enabled.hasMultipleDifferentValues;
        EditorGUI.BeginChangeCheck();
        bool value = EditorGUILayout.Toggle(enabled.boolValue, GUILayout.Width(20));
        if (EditorGUI.EndChangeCheck()) enabled.boolValue = value;
        EditorGUI.showMixedValue = false;
        EditorGUILayout.EndHorizontal();
        if (open && (enabled.boolValue || enabled.hasMultipleDifferentValues))
        {
            EditorGUI.indentLevel++;
            DrawFields(fields);
            EditorGUI.indentLevel--;
        }
        EditorGUILayout.EndVertical();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        using (new EditorGUI.DisabledScope(true)) DrawFields("m_Script");
        if (Fold("maze", "迷路生成設定", true))
            DrawFields("width", "height", "extraWallRemovalRate", "mazeCellPrefab", "root", "cellScale");
        EditorGUILayout.Space();
        Section("箱・感圧板ギミック", "enableKeyBoxGimmick", "pressurePlate", "keyBox", "keyBoxStartPoint", "randomizeKeyBoxPosition", "keyBoxSpawnHeight", "excludeKeyBoxStartCell", "excludeKeyBoxGoalCell", "maxKeyBoxSpawnAttempts", "teleportFallenKeyBox", "keyBoxFallHeight");
        Section("暗証番号ギミック", "enableCodeGimmick", "codeManager", "codeTrigger", "codeWallHeight", "codeWallOffset");
        Section("パズルギミック", "randomizePuzzlePieces", "puzzlePieceSourceRoot", "puzzlePiecesSpawnRoot");
        Section("ボールギミック", "randomizeBallGimmicks", "ballPrefab", "ballSpawnCount", "ballSpawnHeight");
        Section("クモギミック", "randomizeSpiderGimmicks", "spiderPrefab", "spiderGroupCount", "spidersPerGroup", "spiderSpawnHeight", "spiderNavMeshSurface");
        if (Fold("advanced", "詳細設定（通常は変更不要）"))
        {
            DrawFields("player", "playerHeight", "goal", "goalHeight", "removeGoalWall", "goalInset", "rotateGoalTowardMaze", "keyBoxGroundMask", "floorMove");
        }
        serializedObject.ApplyModifiedProperties();
    }
}
