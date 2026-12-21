
#ifndef TOON_LIT_OUTLINE_PASS_INCLUDED
#define TOON_LIT_OUTLINE_PASS_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

//ConstantBufferの開始
CBUFFER_START(UnityPerMaterial)
//シェーダー内で使用するパラメータ
float4 _OutlineColor;  //アウトライン色
float _OutlineWidth;   //アウトライン幅
//ConstantBufferの終了
CBUFFER_END

//頂点データ格納(OS: オブジェクト空間)
struct Attributes
{
    float4 positionOS : POSITION;  //頂点位置
    float3 normalOS : NORMAL;      //法線
};

//クリップ空間に変換された頂点座標の格納※SV_POSITION クリップ空間: カメラの投影変換を適用した後の頂点座標
struct Varyings
{
    float4 positionCS : SV_POSITION; //頂点座標(SC: クリップ空間)
};

//頂点を法線方向に膨らませアウトラインの作成
//input : 頂点データ 入力
Varyings OutlineVertex(Attributes input)
{
    //処理後の頂点座標格納 : 出力
    Varyings output = (Varyings) 0;
    //ifで .shader側で_OUTLINE_ONが定義されているか確認(ON,OFFの判定も)
#if defined(_OUTLINE_ON)

        // 頂点をワールド空間へ変換(WS: ワールド空間)
        float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
        
        //法線をワールド空間へ変換
        float3 normalWS = TransformObjectToWorldNormal(input.normalOS);

        // 法線方向へ頂点に幅を加算
        positionWS += normalWS * _OutlineWidth;
    
        // クリップ空間へ変換後格納
        output.positionCS = TransformWorldToHClip(positionWS);
    
    //else アウトラインが無効の場合
#else
    //頂点拡張なしでクリップ空間に変換後格納
    output.positionCS = TransformObjectToHClip(input.positionOS.xyz);

#endif

    //クリップ空間を返す
    return output;
}

//画面に描画する色の処理
half4 OutlineFragment(Varyings input) : SV_Target
{
    //ifで .shader側で_OUTLINE_ONが定義されているか確認(ON,OFFの判定も)
#if defined(_OUTLINE_ON)
    //_OUTLINE_ONなら_OutlineColorを返す
        return _OutlineColor;
//OFFなら
#else
    //ピクセルの描画を破棄後RGBAが0を返す
    discard;
    return 0;
#endif
}

#endif
