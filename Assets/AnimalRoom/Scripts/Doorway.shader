// Doorway.shader
// Draws a texture onto a mesh (the doorway quad) using SCREEN position instead of
// the mesh's UVs. The pixel at screen position (x, y) shows whatever the portal
// camera rendered at (x, y). It also picks a different texture per eye in VR.

// The name that appears in the material's shader dropdown.
Shader "Portal/Doorway"
{
    // Properties = the slots you see in the material inspector.
    // PortalManager fills these in from code using the exact names "_LeftTex" and "_RightTex".
    Properties
    {
        _LeftTex("Left", 2D) = "black" {}   // what the LEFT eye sees through the doorway
        _RightTex("Right", 2D) = "black" {} // what the RIGHT eye sees through the doorway
    }

    SubShader
    {
        // Tell Unity this is an opaque object and that it's written for URP.
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }

        // Draw both sides of the quad. Unity's built-in Quad is only visible from one side,
        // so this stops the doorway vanishing when you look at it from behind.
        //Cull Off

        Pass
        {
            HLSLPROGRAM

            // Which functions are the two GPU programs:
            #pragma vertex vert      // runs once per mesh corner (vertex)
            #pragma fragment frag    // runs once per pixel (fragment)

            // Compile the version of this shader that supports VR "instancing"
            // (rendering both eyes in one pass).
            #pragma multi_compile_instancing

            // Pull in URP's helper functions (TransformObjectToHClip, TEXTURE2D, etc.).
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // Declare the two textures and their samplers.
            // A "sampler" controls how the texture is read (filtering, wrapping).
            // These macros make the code work on every graphics API.
            TEXTURE2D(_LeftTex);  SAMPLER(sampler_LeftTex);
            TEXTURE2D(_RightTex); SAMPLER(sampler_RightTex);

            // Data coming IN from the mesh, per vertex.
            struct Attributes
            {
                float4 posOS : POSITION;            // vertex position in the object's local space
                UNITY_VERTEX_INPUT_INSTANCE_ID      // VR boilerplate: which eye/instance is this?
            };

            // Data passed from the vertex stage to the pixel stage.
            struct Varyings
            {
                float4 posCS : SV_POSITION;         // final position on screen (clip space)
                float4 screenPos : TEXCOORD0;       // screen position we'll use to sample the textures
                UNITY_VERTEX_OUTPUT_STEREO          // VR boilerplate: carries the eye index forward
            };

            // VERTEX PROGRAM: runs for each corner of the quad.
            Varyings vert(Attributes i)
            {
                Varyings o;

                // VR boilerplate: set up the eye/instance info for this vertex.
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                // Convert the vertex from local space to its final position on screen.
                o.posCS = TransformObjectToHClip(i.posOS.xyz);

                // Convert that position into a form we can turn into 0-1 screen coordinates.
                // This is the key step that replaces normal mesh UVs.
                o.screenPos = ComputeScreenPos(o.posCS);

                return o;
            }

            // FRAGMENT PROGRAM: runs for every pixel the quad covers.
            half4 frag(Varyings i) : SV_Target
            {
                // VR boilerplate: makes unity_StereoEyeIndex valid in this stage.
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                // Divide by w (the "perspective divide") to get screen coordinates from 0 to 1,
                // where (0,0) is one corner of the eye image and (1,1) is the opposite corner.
                float2 uv = i.screenPos.xy / i.screenPos.w;

                // unity_StereoEyeIndex is 0 when drawing the left eye and 1 for the right eye.
                // Read the matching texture at this pixel's own screen position.
                // Since the portal camera used the same projection as the real eye,
                // the image lines up with the doorway's outline on screen.
                return unity_StereoEyeIndex == 0
                    ? SAMPLE_TEXTURE2D(_LeftTex,  sampler_LeftTex,  uv)
                    : SAMPLE_TEXTURE2D(_RightTex, sampler_RightTex, uv);
            }
            ENDHLSL
        }
    }
}
