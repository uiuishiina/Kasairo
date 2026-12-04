using UnityEngine;

public class WaterController : MonoBehaviour
{
    [SerializeField]
    private ComputeShader computeShader;

    private GraphicsBuffer vertexBuffer;

    void Start()
    {
        vertexBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 1000, sizeof(float) * 3);

        var kernel = computeShader.FindKernel("CSMain");

        computeShader.SetBuffer(kernel, "vertexBuffer", vertexBuffer);

        computeShader.Dispatch(kernel, 1000 / 64, 1, 1);
    }

    // Update is called once per frame
    void Update()
    {
       
    }
}
