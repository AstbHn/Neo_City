#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class TagAndLayerSetter : MonoBehaviour
{
    [MenuItem("Tools/Initialize Tags and Layers")]
    static void InitTagsAndLayers()
    {
        AddTags(new List<string> { "SelenaAtk", "DanielAtk", "Clone", "SelenaSkill","EMP","SemiBoss","SemiFire","MBoom","RazerBoom","Razer", "Missile"});
        AddLayers(new List<string> { "TopWall", "BottomWall", "LeftWall", "RightWall","Player","Clone" });
    }

    static void AddTags(List<string> tagsToAdd)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        foreach (string tag in tagsToAdd)
        {
            bool exists = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                tagsProp.InsertArrayElementAtIndex(0);
                tagsProp.GetArrayElementAtIndex(0).stringValue = tag;
            }
        }

        tagManager.ApplyModifiedProperties();
    }

    static void AddLayers(List<string> layersToAdd)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layersProp = tagManager.FindProperty("layers");

        foreach (string layer in layersToAdd)
        {
            bool exists = false;

            for (int i = 8; i < layersProp.arraySize; i++) // 기본 레이어는 0~7 예약됨
            {
                SerializedProperty sp = layersProp.GetArrayElementAtIndex(i);
                if (sp.stringValue == layer)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                for (int j = 8; j < layersProp.arraySize; j++)
                {
                    SerializedProperty sp = layersProp.GetArrayElementAtIndex(j);
                    if (string.IsNullOrEmpty(sp.stringValue))
                    {
                        sp.stringValue = layer;
                        break;
                    }
                }
            }
        }

        tagManager.ApplyModifiedProperties();
    }
}
#endif
