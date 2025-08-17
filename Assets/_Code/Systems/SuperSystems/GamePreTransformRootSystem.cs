using _Code.Systems.SubSystems;
using Latios;
using Latios.Transforms.Systems;
using Unity.Entities;
using TwoBoneIkUpdateSystem = Systems.SubSystems.TwoBoneIkUpdateSystem;

namespace _Code.Systems.SuperSystems
{
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateBefore(typeof(TransformSuperSystem))]
    public partial class GamePreTransformRootSystem : RootSuperSystem
    {
        protected override void CreateSystems()
        {
            GetOrCreateAndAddUnmanagedSystem<IdleClipUpdateSystem>();
            GetOrCreateAndAddUnmanagedSystem<TwoBoneIkUpdateSystem>();
        }
    }
}