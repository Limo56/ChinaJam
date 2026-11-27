#ifndef POSTPROCESSING_FUNCTION_LIBRARY
#define POSTPROCESSING_FUNCTION_LIBRARY

void ComputeWorldPosition_float(float2 UV, float sceneDepth, out float3 worldPosition)
{
    #ifdef SHADERGRAPH_PREVIEW
    worldPosition = float3(1.0f, 1.0f, 1.0f);
    #else

    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
    
    worldPosition = ComputeWorldSpacePosition(UV, sceneDepth, UNITY_MATRIX_I_VP);
    
    #endif
}

// void Hash13_float(float3 In, float scale, out float noiseValue)
// {
//     In *= scale;
//     In  = frac(In * .1031);
//     In += dot(In, In.yzx + 33.33);
//     noiseValue = frac((In.x + In.y) * In.z);
// }

uint pcg_hash(uint input)
{
    uint state = input * 747796405u + 2891336453u;
    uint word = ((state >> ((state >> 28u) + 4u)) ^ state) * 277803737u;
    return (word >> 22u) ^ word;
}

void Hash13_float(float3 In, float scale, out float noiseValue)
{
    uint h = pcg_hash(In.x + pcg_hash(In.y + pcg_hash(In.z)));
    noiseValue = float(h) * (1.0 / 4294967296.0);
}

float hash31(float3 p)
{
    p = frac(p * 0.1031);
    p += dot(p, p.yzx + 33.33);
    return frac((p.x + p.y) * p.z);
}

void Noise3D_float(float3 In, float Scale, out float Out) {
    float3 p = In * Scale;
    float3 i = floor(p);
    float3 f = frac(p);
    //f = f * f * (3.0 - 2.0 * f);
    f = f * f * f * (f * (f * 6 - 15) + 10);

    float n000 = hash31(i + float3(0,0,0));
    float n100 = hash31(i + float3(1,0,0));
    float n010 = hash31(i + float3(0,1,0));
    float n110 = hash31(i + float3(1,1,0));
    float n001 = hash31(i + float3(0,0,1));
    float n101 = hash31(i + float3(1,0,1));
    float n011 = hash31(i + float3(0,1,1));
    float n111 = hash31(i + float3(1,1,1));

    Out = lerp(
        lerp(lerp(n000, n100, f.x), lerp(n010, n110, f.x), f.y),
        lerp(lerp(n001, n101, f.x), lerp(n011, n111, f.x), f.y),
        f.z
    );
}

void FBM_float(float3 In, float Scale, float h, int numOctaves, out float Out)
{ 
    float G = exp2(-h);
    float f = 1.0;
    float a = 1.0;
    //float maxA = 1.0;
    float t = 0.0;
    float noise = 0.0;
    for( int i=0; i<numOctaves; i++ )
    {
        Noise3D_float(f * In, Scale, noise);
        t += a * noise;
        f *= 2.0;
        //maxA += a;
        a *= G;
    }
    Out = t; /// maxA;
}

void SimplePerlinNoise_float(float3 In, float Scale, out float Out)
{
    float res;
    FBM_float(In, Scale, 0.5f, 4, res);
    Out = res;
    
}

void PerlinNoise_float(float3 In, float Scale, out float Out)
{
    float res1;
    //float res2;
    FBM_float(In, Scale, 0.5f, 3, res1);
    // FBM_float(res1, Scale, 0.5f, 4, res2);
    // FBM_float(res2, Scale, 0.5f, 4, res1);
    
    Out = res1;
}


#endif