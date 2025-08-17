using _Code.Components;
using Latios;
using Latios.Kinemation;
using Unity.Burst;
using Unity.Entities;

namespace _Code.Systems.SubSystems
{
    public partial struct IdleClipUpdateSystem : ISystem
    {
        EntityQuery m_entityQuery;

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            m_entityQuery = state.Fluent()
                .WithAspect<OptimizedSkeletonAspect>()
                .With<SingleClip>()
                .Build();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            state.Dependency = new IdleClipUpdateJob
            {
                ElapsedTime = (float)SystemAPI.Time.ElapsedTime
            }.ScheduleParallel(m_entityQuery, state.Dependency);
        }


        [BurstCompile]
        partial struct IdleClipUpdateJob : IJobEntity
        {
            public float ElapsedTime;

            void Execute(OptimizedSkeletonAspect skeleton, in SingleClip singleClip)
            {
                ref var clip = ref singleClip.Blob.Value.clips[0];
                var clipTime = clip.LoopToClipTime(ElapsedTime);

                clip.SamplePose(ref skeleton, clipTime, 1f);
                skeleton.EndSamplingAndSync();
            }
        }
    }
}