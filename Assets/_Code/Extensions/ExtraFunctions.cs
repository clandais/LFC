namespace Unity.Mathematics
{
    public static partial class math
    {
        /// <summary>
        ///     <see cref="QuaternionExt.cs" />
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public static quaternion FromToRotation(float3 from, float3 to)
        {
            var teta = dot(normalize(from), normalize(to));
            if (teta >= 1f)
                return Mathematics.quaternion.identity;

            if (teta <= -1f)
            {
                var axis = cross(from, right());
                if (lengthsq(axis) == 0f)
                    axis = cross(from, up());

                return Mathematics.quaternion.AxisAngle(axis, PI);
            }

            return Mathematics.quaternion.AxisAngle(normalize(cross(from, to)), acos(teta));
        }

        public static float TriangleAngle(float aLen, float bLen, float cLen)
        {
            var c = clamp((aLen * aLen + bLen * bLen - aLen * aLen) / (cLen * cLen) / 2.0f, -1.0f, 1.0f);
            return acos(c);
        }
    }
}