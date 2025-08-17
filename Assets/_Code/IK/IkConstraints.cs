using Latios.Kinemation;
using Latios.Transforms;
using Unity.Mathematics;
using UnityEngine;

namespace IK
{
    public class IkConstraints
    {
        const float k_SqrEpsilon = 1e-8f;

        /// <summary>
        ///     Solves a two-bone IK constraint for the specified bones and target transform.
        /// </summary>
        /// <param name="rootBone">
        ///     The root bone of the two-bone IK chain. (i.e. Upper Arm)
        /// </param>
        /// <param name="midBone">
        ///     The mid bone of the two-bone IK chain. (i.e. Lower Arm)
        /// </param>
        /// <param name="tipBone">
        ///     The tip bone of the two-bone IK chain. (i.e. Hand)
        /// </param>
        /// <param name="targetTransform">
        ///     The target transform that the tip bone should reach towards.
        /// </param>
        /// <param name="hintTransform">
        ///     An optional hint transform that can be used to influence the bending direction of the IK chain.
        /// </param>
        /// <param name="positionWeight">
        ///     The weight for which target position has an effect on IK calculations. This is a value in between 0 and 1.
        /// </param>
        /// <param name="rotationWeight">
        ///     The weight for which target rotation has an effect on IK calculations. This is a value in between 0 and 1.
        /// </param>
        public static void SolveTwoBoneIkConstraint(ref OptimizedBone rootBone,
            ref OptimizedBone midBone,
            ref OptimizedBone tipBone,
            in WorldTransform targetTransform,
            in WorldTransform hintTransform,
            float positionWeight,
            float rotationWeight)
        {
            if (tipBone.parent.index != midBone.index || midBone.parent.index != rootBone.index)
            {
                Debug.LogError("TwoBoneIkConstraint bones are not in a valid hierarchy.");
                return;
            }

            var aPosition = rootBone.worldPosition;
            var bPosition = midBone.worldPosition;
            var cPosition = tipBone.worldPosition;

            var tPosition = math.lerp(cPosition, targetTransform.position, positionWeight);
            var tRotation = math.slerp(tipBone.worldRotation, targetTransform.rotation,
                rotationWeight);

            var ab = bPosition - aPosition;
            var bc = cPosition - bPosition;
            var ac = cPosition - aPosition;
            var at = tPosition - aPosition;

            var abLength = math.length(ab);
            var bcLength = math.length(bc);
            var acLength = math.length(ac);
            var atLength = math.length(at);

            var oldAbcAngle = math.TriangleAngle(acLength, abLength, bcLength);
            var newAbcAngle = math.TriangleAngle(atLength, abLength, bcLength);


            // Bend normal strategy is to take whatever has been provided in the animation
            // stream to minimize configuration changes, however if this is collinear
            // try computing a bend normal given the desired target position.
            // If this also fails, try resolving axis using hint if provided.
            var axis = math.cross(ab, bc);
            if (math.lengthsq(axis) < k_SqrEpsilon)
            {
                axis = math.cross(hintTransform.position - aPosition, bc);

                if (math.lengthsq(axis) < k_SqrEpsilon) axis = math.cross(at, bc);
                if (math.lengthsq(axis) < k_SqrEpsilon) axis = math.up();
            }

            axis = math.normalize(axis);


            var a = .5f * (oldAbcAngle - newAbcAngle);
            var sin = math.sin(a);
            var cos = math.cos(a);
            var deltaR = new quaternion(axis.x * sin, axis.y * sin, axis.z * sin, cos);

            midBone.worldRotation = math.mul(deltaR, midBone.worldRotation);

            cPosition              = tipBone.worldPosition;
            ac                     = cPosition - aPosition;
            rootBone.worldRotation = math.mul(math.FromToRotation(ac, at), rootBone.worldRotation);

            var acSqrMag = math.lengthsq(ac);
            if (acSqrMag > 0f)
            {
                bPosition = midBone.worldPosition;
                cPosition = tipBone.worldPosition;
                ab        = bPosition - aPosition;
                ac        = cPosition - aPosition;

                var acNorm = ac / math.sqrt(acSqrMag);
                var ah = hintTransform.position - aPosition;
                var abProj = ab - acNorm * math.dot(ab, acNorm);
                var ahProj = ah - acNorm * math.dot(ah, acNorm);

                var maxReach = abLength + bcLength;

                if (math.lengthsq(abProj) > maxReach * maxReach * 0.001f && math.lengthsq(ahProj) > 0)
                {
                    var hintR = math.FromToRotation(abProj, ahProj);
                    rootBone.worldRotation = math.mul(hintR, rootBone.worldRotation);
                }
            }

            tipBone.worldRotation = tRotation;
        }
    }
}