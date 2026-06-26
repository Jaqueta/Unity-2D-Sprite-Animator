#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace GabrielBigardi.SpriteAnimator
{
    public class AssetHandler
    {
        [OnOpenAsset()]
#if UNITY_6000_5_OR_NEWER
        public static bool OpenEditor(EntityId entityId, int line)
        {
            SpriteAnimationObject obj = EditorUtility.EntityIdToObject(entityId) as SpriteAnimationObject;
#else
        public static bool OpenEditor(int instanceId, int line)
        {
            SpriteAnimationObject obj = EditorUtility.InstanceIDToObject(instanceId) as SpriteAnimationObject;
#endif
            if (obj != null)
            {
                SpriteAnimationEditorWindow.Open(obj);
                return true;
            }
            return false;
        }
    }

    [CustomEditor(typeof(SpriteAnimationObject))]
    public class SpriteAnimationCustomEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            if (GUILayout.Button("Open Editor"))
            {
                SpriteAnimationEditorWindow.Open((SpriteAnimationObject)target);
            }
        }
    }

}
#endif