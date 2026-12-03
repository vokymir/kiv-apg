using Apg_ex.Exercises.Ex09;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK_tutorial.Objects;
using OpenTK_tutorial.Shaders;

namespace Apg_ex.Objects
{
    internal class DelaunayWireframe : GameObject
    {
        private float[] normals;
        private float[] colors;
        private float[] uvs;
        private Vector3 wireColor;

        /// <summary>
        /// Builds a wireframe mesh directly from a space-delimited CSV file.
        /// </summary>
        public DelaunayWireframe(Vector3 scale, Vector3 rotation, Vector3 translation, string csvPath, Vector3? lineColor = null)
        {
            CSVFile csv = new CSVFile();
            csv.LoadFile(csvPath);

            InitGeometry(csv.Vertex, csv.Normal, lineColor ?? new Vector3(0.0f, 0.85f, 1.0f));

            this.Scale = scale;
            this.Rotation = rotation;
            this.Translation = translation;
        }

        /// <summary>
        /// Builds a wireframe mesh from an existing vertex array.
        /// </summary>
        public DelaunayWireframe(Vector3 scale, Vector3 rotation, Vector3 translation, float[] sourceVertices, Vector3? lineColor = null)
        {
            InitGeometry(sourceVertices, null, lineColor ?? new Vector3(0.0f, 0.85f, 1.0f));

            this.Scale = scale;
            this.Rotation = rotation;
            this.Translation = translation;
        }

        private void InitGeometry(float[] sourceVertices, float[]? sourceNormals, Vector3 color)
        {
            this.wireColor = color;
            this.vertices = (float[])sourceVertices.Clone();

            int vertCount = vertices.Length / 3;
            this.normals = sourceNormals != null && sourceNormals.Length == vertices.Length
                ? (float[])sourceNormals.Clone()
                : new float[vertCount * 3];

            this.colors = new float[vertCount * 3];
            this.uvs = new float[vertCount * 2];

            for (int i = 0; i < vertCount; i++)
            {
                if (sourceNormals == null)
                {
                    normals[3 * i + 2] = 1f;
                }

                colors[3 * i + 0] = wireColor.X;
                colors[3 * i + 1] = wireColor.Y;
                colors[3 * i + 2] = wireColor.Z;
            }

            int[] triangles = DelaunayTriangulation.Triangulate(this.vertices);
            this.indices = DelaunayTriangulation.ExtractWireframeEdges(triangles);
        }

        public override void Initialize()
        {
            VertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(VertexArrayObject);

            int vertexCount = vertices.Length / 3;
            int vec3Bytes = vertexCount * 3 * sizeof(float);
            int vec2Bytes = vertexCount * 2 * sizeof(float);

            VertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, 3 * vec3Bytes + vec2Bytes, 0, BufferUsageHint.StaticDraw);

            // 0 - vertices
            GL.BufferSubData(BufferTarget.ArrayBuffer, 0, vec3Bytes, vertices);
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 0, 0);

            // 2 - normals
            GL.BufferSubData(BufferTarget.ArrayBuffer, vec3Bytes, vec3Bytes, normals);
            GL.EnableVertexAttribArray(2);
            GL.VertexAttribPointer(2, 3, VertexAttribPointerType.Float, false, 0, vec3Bytes);

            // 3 - color
            GL.BufferSubData(BufferTarget.ArrayBuffer, 2 * vec3Bytes, vec3Bytes, colors);
            GL.EnableVertexAttribArray(3);
            GL.VertexAttribPointer(3, 3, VertexAttribPointerType.Float, false, 0, 2 * vec3Bytes);

            // 8 - uvs
            GL.BufferSubData(BufferTarget.ArrayBuffer, 3 * vec3Bytes, vec2Bytes, uvs);
            GL.EnableVertexAttribArray(8);
            GL.VertexAttribPointer(8, 2, VertexAttribPointerType.Float, false, 0, 3 * vec3Bytes);

            // indices (line pairs)
            ElementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            GL.BindVertexArray(0);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
        }

        public override void Draw(ShaderProgram shader)
        {
            if (indices == null || indices.Length == 0)
                return;

            shader.SetModel(model);

            GL.BindVertexArray(VertexArrayObject);
            GL.LineWidth(1.5f);
            GL.DrawElements(PrimitiveType.Lines, indices.Length, DrawElementsType.UnsignedInt, 0);
            GL.BindVertexArray(0);
        }

    }
}