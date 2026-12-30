using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ResoniteSDK
{
    public static class ShaderHeuristics
    {
        /// <summary>
        /// Attempts to determine if the shader is unlit - that is it doesn't react to any lights
        /// in the scene
        /// </summary>
        /// <param name="shader">Shader to determine</param>
        /// <returns>True if the heuristics determines that it's likely unlit. False otherwise.</returns>
        public static bool IsShaderUnlit(this Shader shader)
        {
            // Note: To my knowledge, there's not a foolproof way to determine this, but there's a few
            // things we can look at that would automatically disqualify the shader from being unlit
            // so we check for a number of them. This logic can be expanded or improved over time.

            // If it has any keywords that are associated with shaders that respond to lights
            // do not consider it unlit
            if (shader.keywordSpace.keywords.Any(k =>
            {
                if (k.name == "VERTEXLIGHT_ON"
                    || k.name == "LIGHTPROBE_SH"
                    || k.name == "DYNAMICLIGHTMAP_ON"
                    || k.name == "LIGHTMAP_ON"

                    // TODO!!! Should check if ALL three are present at the same time?
                    || k.name == "DIRECTIONAL"
                    || k.name == "POINT"
                    || k.name == "SPOT"
                    )
                    return true;

                return false;
            }))
                return false;

            // It passed everything, so consider it unlit
            return true;
        }
    }
}
