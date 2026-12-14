using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace OpenTK_tutorial
{
    internal class GeomRenderShader(string vertexPath, string fragmentPath, string geomPath) : ShaderProgram(vertexPath, fragmentPath)
    {
        string geomPath = geomPath;
        int GeomShader;

        internal override void CreateShaders(string VertexShaderSource, string FragmentShaderSource)
        {
            base.CreateShaders(VertexShaderSource, FragmentShaderSource);
         
            GeomShader = GL.CreateShader(ShaderType.GeometryShader);
            GL.ShaderSource(GeomShader, File.ReadAllText(geomPath));
        }

        internal override void CompileShaders()
        {
            base.CompileShaders();

            GL.CompileShader(GeomShader);
            GL.GetShader(GeomShader, ShaderParameter.CompileStatus, out int success3);
            if (success3 == 0)
                Console.WriteLine(GL.GetShaderInfoLog(GeomShader));
        }

        internal override void LinkShaders()
        {
            Handle = GL.CreateProgram();

            GL.AttachShader(Handle, VertexShader);
            GL.AttachShader(Handle, GeomShader);
            GL.AttachShader(Handle, FragmentShader);

            GL.LinkProgram(Handle);

            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetProgramInfoLog(Handle);
                Console.WriteLine(infoLog);
            }
        }

        internal override void SetUniforms(Matrix4 view, Matrix4 projection)
        {
            int location = GL.GetUniformLocation(Handle, "texture0");
            GL.Uniform1(location, 0);
        }
    }
}
