using System;
using Latios;
using Latios.Kinemation;
using Latios.Transforms;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace _Code.Components
{
    public struct SingleClip : IComponentData
    {
        public BlobAssetReference<SkeletonClipSetBlob> Blob;
    }


    [Serializable]
    public struct TwoBoneIkConstraint : IBufferElementData
    {
        [NonSerialized] public FixedString32Bytes TipBoneName;
        [NonSerialized] public FixedString32Bytes MidBoneName;
        [NonSerialized] public FixedString32Bytes RootBoneName;

        [Range(0f, 1f)] public float PositionWeight;
        [Range(0f, 1f)] public float RotationWeight;

        [NonSerialized] public EntityWith<WorldTransform> TargetTransformSource;
        [NonSerialized] public EntityWith<WorldTransform> HintTransformSource;
    }
}