using System;
using System.Collections.Generic;
using _Code.Components;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace _Code.Authoring
{
    public class TwoBoneIkRigAuthoring : MonoBehaviour
    {
        [SerializeField] List<TwoBoneSerializedIkConstraint> twoBoneIkConstraints;

        class TwoBoneIkRigAuthoringBaker : Baker<TwoBoneIkRigAuthoring>
        {
            public override void Bake(TwoBoneIkRigAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);

                var constraintBuffer = AddBuffer<TwoBoneIkConstraint>(entity);


                foreach (var constraint in authoring.twoBoneIkConstraints)
                {
                    if (constraint.HintTransformSource == null
                        || constraint.TargetTransformSource == null)
                    {
                        Debug.LogError(
                            "TwoBoneIkConstraint must have both TargetTransformSource and HintTransformSource set.");

                        return;
                    }


                    if (constraint.RootBone == null
                        || constraint.MidBone == null
                        || constraint.TipBone == null)
                    {
                        Debug.LogError("TwoBoneIkConstraint must have RootBone, MidBone, and TipBone set.");
                        return;
                    }

                    var ikConstraint = constraint.Constraint;
                    ikConstraint.TargetTransformSource =
                        GetEntity(constraint.TargetTransformSource, TransformUsageFlags.Dynamic);

                    ikConstraint.HintTransformSource =
                        GetEntity(constraint.HintTransformSource, TransformUsageFlags.Dynamic);

                    ikConstraint.TipBoneName  = new FixedString32Bytes(constraint.TipBone.name);
                    ikConstraint.MidBoneName  = new FixedString32Bytes(constraint.MidBone.name);
                    ikConstraint.RootBoneName = new FixedString32Bytes(constraint.RootBone.name);


                    constraintBuffer.Add(ikConstraint);
                }
            }
        }
    }

    [Serializable]
    public struct TwoBoneSerializedIkConstraint
    {
        public TwoBoneIkConstraint Constraint;

        public Transform TargetTransformSource;
        public Transform HintTransformSource;

        public Transform RootBone;
        public Transform MidBone;
        public Transform TipBone;
    }
}