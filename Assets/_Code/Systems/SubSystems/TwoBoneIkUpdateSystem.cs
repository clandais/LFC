using _Code.Components;
using IK;
using Latios;
using Latios.Kinemation;
using Latios.Transforms;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace Systems.SubSystems
{
    public partial struct TwoBoneIkUpdateSystem : ISystem
    {
        EntityQuery m_entityQuery;

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            m_entityQuery = state.Fluent()
                .WithAspect<OptimizedSkeletonAspect>()
                .With<SkeletonBindingPathsBlobReference>()
                .With<TwoBoneIkConstraint>()
                .Build();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            state.Dependency = new TwoBoneIkJob
            {
                WorldTransforms = SystemAPI.GetComponentLookup<WorldTransform>(true)
            }.ScheduleParallel(m_entityQuery, state.Dependency);
        }

        [BurstCompile]
        partial struct TwoBoneIkJob : IJobEntity
        {
            [ReadOnly] public ComponentLookup<WorldTransform> WorldTransforms;

            const float k_SqrEpsilon = 1e-8f;

            void Execute(OptimizedSkeletonAspect skeletonAspect,
                in DynamicBuffer<TwoBoneIkConstraint> ikConstraint,
                in SkeletonBindingPathsBlobReference bindingPaths)
            {
                foreach (var constraint in ikConstraint)
                {
                    if (!bindingPaths.blob.Value.TryGetFirstPathIndexThatStartsWith(constraint.TipBoneName,
                            out var tipBoneidx))
                        return;


                    if (!bindingPaths.blob.Value.TryGetFirstPathIndexThatStartsWith(constraint.MidBoneName,
                            out var midBoneidx))
                        return;

                    if (!bindingPaths.blob.Value.TryGetFirstPathIndexThatStartsWith(constraint.RootBoneName,
                            out var rootBoneidx))
                        return;

                    var rootBone = skeletonAspect.bones[rootBoneidx];
                    var midBone = skeletonAspect.bones[midBoneidx];
                    var tipBone = skeletonAspect.bones[tipBoneidx];

                    var targetTransform = WorldTransforms[constraint.TargetTransformSource];
                    var hintTransform = WorldTransforms[constraint.HintTransformSource];

                    IkConstraints.SolveTwoBoneIkConstraint(
                        ref rootBone, ref midBone, ref tipBone,
                        in targetTransform, in hintTransform,
                        constraint.PositionWeight, constraint.RotationWeight);
                }
            }
        }
    }
}