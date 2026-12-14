using OpenTK.Mathematics;

namespace OpenTK_tutorial
{
    internal class RenderShader : ShaderProgram
    {
        public RenderShader(string vertexPath, string fragmentPath) : base(vertexPath, fragmentPath)
        {
        }

        internal override void SetUniforms(Matrix4 view, Matrix4 projection)
        {
        }
    }
}
