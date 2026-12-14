using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Pong/Stage Catalog")]
public class StageCatalog : ScriptableObject
{
    [SerializeField] private StageData[] stages = new StageData[0];

    public IReadOnlyList<StageData> Stages => stages;
}
