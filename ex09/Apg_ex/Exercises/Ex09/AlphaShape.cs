using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK_tutorial.Objects;
using OpenTK_tutorial.Shaders;

namespace Apg_ex.Exercises.Ex09
{
    internal struct Edge : IEquatable<Edge>
    {
        public int U, V;
        public Edge(int u, int v)
        {
            U = v;
            V = u;
            if (u < v)
            {
                U = u;
                V = v;
            }
        }
        public bool Equals(Edge other) => U == other.U && V == other.V;
        public override bool Equals(object? obj) => obj is Edge e && Equals(e);
        public override int GetHashCode() => HashCode.Combine(U, V);
    }

    internal class AlphaShape : GameObject
    {

        private float[] normals;
        private float[] colors;
        private float[] uvs;
        private Vector3 wireColor;

        /// <summary>
        /// Triangle indices (3 per triangle) that satisfy circumradius <= alpha.
        /// </summary>
        public int[] AlphaTriangles { get; private set; }

        /// <summary>
        /// Creates an alpha shape directly from a point cloud and delaunay triangles
        /// </summary>
        /// <param name="cloud"> Point cloud </param>
        /// <param name="triangles"> Delaunay triangles </param>
        /// <param name="alpha"> Alpha </param>
        /// <param name="lineColor"> Line color </param>
        /// <param name="boundaryOnly"> Render only the outer hull perimeter? </param>
        public AlphaShape(PointCloud cloud, int[] triangles, float alpha, Vector3? lineColor = null, bool boundaryOnly = true)
        {
            this.Scale = cloud.Scale;
            this.Rotation = cloud.Rotation;
            this.Translation = cloud.Translation;
            this.wireColor = lineColor ?? new Vector3(1.0f, 0.35f, 0.1f);

            this.vertices = (float[])cloud.Vertices.Clone();
            int vertCount = vertices.Length / 3;

            this.normals = new float[vertCount * 3];
            this.colors = new float[vertCount * 3];
            this.uvs = new float[vertCount * 2];

            for (int i = 0; i < vertCount; i++)
            {
                normals[3 * i + 2] = 1f; // all normals are (0, 0, 1)
                colors[3 * i + 0] = wireColor.X;
                colors[3 * i + 1] = wireColor.Y;
                colors[3 * i + 2] = wireColor.Z;
            }

            this.AlphaTriangles = triangles; // FilterTriangles(this.vertices, triangles, alpha);
            this.AlphaTriangles = FilterTriangles(this.vertices, triangles, alpha);
            this.indices = boundaryOnly
                ? ExtractBoundaryEdges(this.AlphaTriangles)
                : DelaunayTriangulation.ExtractWireframeEdges(this.AlphaTriangles);
        }

        /// <summary>
        /// Filter delaunay triangles
        /// - prune triangles that are bigger than alpha
        /// </summary>
        public static int[] FilterTriangles(float[] vertices, int[] triangles, float alpha)
        {
            if (alpha <= 0f || triangles.Length < 3)
                return Array.Empty<int>();

            var validTriangles = new List<int>(triangles.Length);

            // TODO
            // go through all triangles
            // - triangles saved in array triangles as [t0_a, t0_b, t0_c, t1_a, t1_b, t1_c]
            //      - get the point coordinates
            //          - vertices stored in array vertices as [x0, y0, z0, x1, y1, z1, ...]
            //      - if circumradius of the triangle is smaller than or equal to alpha, add it to valid triangles
            //          - we can use Triangle.ComputeCircumradius(a, b, c) !!!!

            for (int t = 0; t < triangles.Length; t += 3)
            {
                int a_idx = triangles[t];
                int b_idx = triangles[t + 1];
                int c_idx = triangles[t + 2];

                Vector2 a = new Vector2(vertices[3 * a_idx], vertices[3 * a_idx + 1]);
                Vector2 b = new Vector2(vertices[3 * b_idx], vertices[3 * b_idx + 1]);
                Vector2 c = new Vector2(vertices[3 * c_idx], vertices[3 * c_idx + 1]);

                var circumradius = Triangle.ComputeCircumradius(a, b, c);
                if (circumradius <= alpha)
                {
                    validTriangles.Add(a_idx);
                    validTriangles.Add(b_idx);
                    validTriangles.Add(c_idx);
                }
            }
            
            return validTriangles.ToArray();
        }

        /// <summary>
        /// Extract boundary edges of the alpha shape
        /// </summary>
        public static uint[] ExtractBoundaryEdges(int[] alphaTriangles)
        {
            if (alphaTriangles.Length == 0)
                return Array.Empty<uint>();

            // TODO
            var edgeCounts = new Dictionary<Edge, int>(); // for each edge counts how many times it is used
            // go through all alpha triangles
            //      - add all its edges to dictionary edgeCounts
            //           - in Edge are stored the indices of the vertices making up an edge
            for (int t = 0; t < alphaTriangles.Length; t += 3)
            {
                var e1 = new Edge(alphaTriangles[t], alphaTriangles[t + 1]);
                AddEdge(edgeCounts,e1);
                var e2 = new Edge(alphaTriangles[t+1], alphaTriangles[t + 2]);
                AddEdge(edgeCounts,e2);
                var e3 = new Edge(alphaTriangles[t+2], alphaTriangles[t]);
                AddEdge(edgeCounts,e3);
            }


            // go through the dictionary edgeCounts
            // if an edge was added only once -> it is on the boundary
            // - in the dictionary are stored counters how many times the key (edge) was added
            var boundaryIndices = new List<uint>();
            foreach(var (e,count) in edgeCounts)
            {
                if (count == 1) // hahaaa
                {
                    boundaryIndices.Add((uint)e.U);
                    boundaryIndices.Add((uint)e.V);
                }
            }

            return boundaryIndices.ToArray();
        }

        /// <summary>
        /// Add to dictionary
        /// - dictionary contains counters how many times the same key was added
        /// </summary>
        private static void AddEdge(Dictionary<Edge, int> counts, Edge edge)
        {
            counts[edge] = counts.TryGetValue(edge, out int c) ? c + 1 : 1;
        }

        // %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%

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

            GL.BufferSubData(BufferTarget.ArrayBuffer, 0, vec3Bytes, vertices);
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 0, 0);

            GL.BufferSubData(BufferTarget.ArrayBuffer, vec3Bytes, vec3Bytes, normals);
            GL.EnableVertexAttribArray(2);
            GL.VertexAttribPointer(2, 3, VertexAttribPointerType.Float, false, 0, vec3Bytes);

            GL.BufferSubData(BufferTarget.ArrayBuffer, 2 * vec3Bytes, vec3Bytes, colors);
            GL.EnableVertexAttribArray(3);
            GL.VertexAttribPointer(3, 3, VertexAttribPointerType.Float, false, 0, 2 * vec3Bytes);

            GL.BufferSubData(BufferTarget.ArrayBuffer, 3 * vec3Bytes, vec2Bytes, uvs);
            GL.EnableVertexAttribArray(8);
            GL.VertexAttribPointer(8, 2, VertexAttribPointerType.Float, false, 0, 3 * vec3Bytes);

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

            int isTexLoc = GL.GetUniformLocation(shader.Handle, "isTex");
            if (isTexLoc != -1)
                GL.Uniform1(isTexLoc, 0f);

            int baseColorLoc = GL.GetUniformLocation(shader.Handle, "baseColor");
            if (baseColorLoc != -1)
                GL.Uniform3(baseColorLoc, wireColor);

            GL.BindVertexArray(VertexArrayObject);
            GL.LineWidth(2.0f);
            GL.DrawElements(PrimitiveType.Lines, indices.Length, DrawElementsType.UnsignedInt, 0);
            GL.BindVertexArray(0);
        }
    }
}