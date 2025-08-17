using _Code.Components;
using Latios.Authoring;
using Latios.Kinemation;
using Latios.Kinemation.Authoring;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace _Code.Authoring
{
    [DisallowMultipleComponent]
    public class SingleClpAuthoring : MonoBehaviour
    {
        [SerializeField] AnimationClip singleClip;


        [TemporaryBakingType]
        struct SingleClipSmartBakeItem : ISmartBakeItem<SingleClpAuthoring>
        {
            SmartBlobberHandle<SkeletonClipSetBlob> m_blobber;

            public bool Bake(SingleClpAuthoring authoring, IBaker baker)
            {
                baker.AddComponent<SingleClip>(baker.GetEntity(TransformUsageFlags.Dynamic));
                var clips = new NativeArray<SkeletonClipConfig>(1, Allocator.Temp);
                clips[0] = new SkeletonClipConfig
                {
                    clip     = authoring.singleClip,
                    settings = SkeletonClipCompressionSettings.kDefaultSettings
                };

                m_blobber = baker.RequestCreateBlobAsset(baker.GetComponent<Animator>(), clips);

                return true;
            }

            public void PostProcessBlobRequests(EntityManager entityManager, Entity entity)
            {
                entityManager.SetComponentData(entity, new SingleClip
                {
                    Blob = m_blobber.Resolve(entityManager)
                });
            }
        }

        class IdleClipBaker : SmartBaker<SingleClpAuthoring, SingleClipSmartBakeItem> { }

        class IdleClipAuthoringBaker : Baker<SingleClpAuthoring>
        {
            public override void Bake(SingleClpAuthoring authoring) { }
        }
    }
}