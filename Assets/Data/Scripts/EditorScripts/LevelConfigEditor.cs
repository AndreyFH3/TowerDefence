#if UNITY_EDITOR
using System.Linq;
using Levels.Info;
using UnityEditor;
using UnityEngine;

namespace EditorScripts
{
    [CustomEditor(typeof(LevelInfoContainer))]
    public class LevelConfigEditor : Editor
    {
        private int _selectedIndex;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var container = (LevelInfoContainer)target;
            var levels = container.LevelsInfo.Where(level => level != null).ToArray();
            if (levels.Length == 0)
            {
                EditorGUILayout.HelpBox("В каталоге нет уровней.", MessageType.Warning);
                return;
            }

            var levelIds = System.Array.ConvertAll(levels, level => level.LevelId ?? string.Empty);
            _selectedIndex = EditorGUILayout.Popup("Уровень", Mathf.Clamp(_selectedIndex, 0, levels.Length - 1), levelIds);
            var currentLevel = levels[_selectedIndex];

            using (new EditorGUI.DisabledScope(Selection.activeGameObject == null))
            {
                if (GUILayout.Button("Собрать точки из дочерних объектов"))
                {
                    var parent = Selection.activeGameObject.transform;
                    var points = new Vector3[parent.childCount];
                    for (int i = 0; i < points.Length; i++)
                        points[i] = parent.GetChild(i).position;

                    SetPoints(container, currentLevel, points);
                }
            }

            if (GUILayout.Button("Очистить точки"))
                SetPoints(container, currentLevel, System.Array.Empty<Vector3>());
        }

        private static void SetPoints(LevelInfoContainer container, LevelInfo level, Vector3[] points)
        {
            Undo.RecordObject(container, "Change level route");
            level.SetPoints(points);
            EditorUtility.SetDirty(container);
            AssetDatabase.SaveAssets();
        }
    }
}
#endif
