using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDataIcon", menuName = "MergeGame", order = 0)]
public class DataIcon : ScriptableObject
{
    public string iconName;
    public Sprite iconSprite;
    public int iconLevel;

    public GameObject iconPrefabs;
    public DataIcon nextIcon;

    public int iconScore;
}
