using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LootBox))]
public class LootBoxEditor : Editor
{
    private LootBox lootBox;

    private void OnEnable()
    {
        lootBox = (LootBox)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(10);

        if (GUILayout.Button("Force Open"))
        {
            lootBox.Open();
        }

        if (GUILayout.Button("Force Close"))
        {
            lootBox.Close();
        }
    }
}
