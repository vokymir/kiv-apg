using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK_tutorial.Objects;
using OpenTK_tutorial.Shaders;

namespace Apg_ex.Exercises.Ex09
{
    internal struct Triangle : IEquatable<Triangle>
    {
        public int A, B, C;
        public float Circumradius;
        public float Threshold;
        public bool Active;

        public Triangle(int a, int b, int c, float circumradius, float threshold)
        {
            A = a;
            B = b;
            C = c;
            Circumradius = circumradius;
            Threshold = threshold;
            Active = true;
        }

        public Triangle(int a, int b, int c)
        {
            A = a; B = b; C = c;
        }

        /// <summary>
        /// Compute the circumradius of a triangle
        /// - p0, p1, p2 are the coordinates of the triangle vertices
        /// </summary>
        public static float ComputeCircumradius(Vector2 p0, Vector2 p1, Vector2 p2)
        {
            // TODO
            // size of triangle sides
            float a = (p1-p0).Length;
            float b = (p2-p1).Length;
            float c = (p0-p2).Length;

            // semi-perimeter
            float s = (a + b + c) / 2;
            float area = MathF.Sqrt(s * (s - a) * (s - b) * (s - c));

            float radius = (a * b * c) / (4 * area);

            return radius;
        }

        public bool Equals(Triangle other)
        {
            return A == other.A && B == other.B && C == other.C;
        }

        public override bool Equals(object? obj) =>
            obj is Triangle other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(A, B, C);
    }

    internal class DelaunayCarving : GameObject
    {
        private float[] normals;
        private float[] colors;
        private float[] uvs;
        private Vector3 wireColor;

        /// <summary>
        /// Triangle indices (3 per triangle) after carving
        /// </summary>
        public int[] CarvedTriangles { get; private set; }

        /// <summary>
        /// Carves a 2D Delaunay triangulation into a concave hull.
        /// </summary>
        /// <param name="cloud"> Point cloud </param>
        /// <param name="triangles"> Delaunay triangulation </param>
        /// <param name="k"> Number of nearest neighbors </param>
        /// <param name="beta"> Boundary tightness multiplier (1.2 - 1.8) </param>
        /// <param name="lineColor"> Line color </param>
        /// <param name="boundaryOnly"> Render only the outer hull perimeter? </param>
        public DelaunayCarving(PointCloud cloud, int[] triangles, int k = 5, float beta = 0.8f, Vector3? lineColor = null, bool boundaryOnly = true)
        {
            this.Scale = cloud.Scale;
            this.Rotation = cloud.Rotation;
            this.Translation = cloud.Translation;
            this.wireColor = lineColor ?? new Vector3(0.2f, 0.95f, 0.6f);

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

            this.CarvedTriangles = Carve(this.vertices, triangles, k, beta);
            this.indices = boundaryOnly
                ? ExtractBoundaryEdges(this.CarvedTriangles)
                : DelaunayTriangulation.ExtractWireframeEdges(this.CarvedTriangles);
        }

        /// <summary>
        /// Filter delaunay triangles
        /// - prune from outside in
        /// </summary>
        public static int[] Carve(float[] vertices, int[] triangleIndices, int k = 5, float beta = 1.5f)
        {
            int pointCount = vertices.Length / 3;
            int triCount = triangleIndices.Length / 3;
            if (pointCount < 3 || triCount == 0)
                return Array.Empty<int>();

            // get points coordinates
            var pts = new Vector2[pointCount];
            for (int i = 0; i < pointCount; i++)
                pts[i] = new Vector2(vertices[3 * i], vertices[3 * i + 1]);

            // compute local characteristic length L(p_i) = mean euclidean distance to k nearest points
            float[] localLength = ComputeCharacteristicLengths(pts, k);

            // active triangle list and active edge incidence counts
            var tris = new Triangle[triCount];
            var edgeCounts = new Dictionary<Edge, int>(triCount * 2); // for each edge counts how many times it is used

            // create Triangle structs
            for (int t = 0; t < triCount; t++)
            {
                // TODO
                // create triangle
                // needs:
                // - indices of a, b, c
                // - circumradius (Triangle.ComputeCircumradius)
                // - maximum allowed threshold (local characteristic lengths are precomputed!!)
                int a = triangleIndices[3 * t];
                int b = triangleIndices[3 * t + 1];
                int c = triangleIndices[3 * t + 2];
                float circumradius = Triangle.ComputeCircumradius(pts[a], pts[b], pts[c]);

                float max_all_threshold = MathF.Max(localLength[a], MathF.Max(localLength[b], localLength[c]));

                tris[t] = new Triangle(a, b, c, circumradius, max_all_threshold * beta);

                // add all its edges to edgeCounts - use method IncrementEdge()
                IncrementEdge(edgeCounts, new Edge(a, b), 1);
                IncrementEdge(edgeCounts, new Edge(b, c), 1);
                IncrementEdge(edgeCounts, new Edge(c, a), 1); // TODO: is it 1????
            }

            // iteratively peel boundary candidates until convergence
            // = repeat until no triangles are removed
            // each iteration removes one layer of triangles off the outer boundary
            bool removedAny = true;
            while (removedAny)
            {
                removedAny = false;

                // precomputing...
                // mark which vertices currently lie on a boundary edge
                // - go through edgeCounts and find out which are used only by one triangle
                bool[] onBoundary = new bool[pointCount]; // array marking which VERTICES lie on boundary
                foreach (var kvp in edgeCounts)
                {
                    if (kvp.Value == 1)
                    {
                        onBoundary[kvp.Key.U] = true;
                        onBoundary[kvp.Key.V] = true;
                    }
                }

                // carving...

                // TODO
                // get boundary candidates (triangles with >= 1 edge that is contained in only 1 active triangle)
                // - go through all triangles
                //      - process only still active ones
                //      - count how many boundary edges does the triangle have (use CountBoundaryEdges method)
                //      - if the triangle has at least one boundary edge and its circumradius is bigger than its threshold
                //              - add it to boundary candidates
                var candidates = new List<int>();

                for (int t = 0; t < triCount; ++t)
                {
                    if (!tris[t].Active) { continue; }

                    int be = CountBoundaryEdges(tris[t], edgeCounts);
                    if (be >= 1 && tris[t].Circumradius > tris[t].Threshold)
                    {
                        candidates.Add(t);
                    }
                }

                // sort the candidates according to their circumradius -> largest exterior triangles are carved first
                candidates.Sort((i, j) => tris[j].Circumradius.CompareTo(tris[i].Circumradius));

                // validate topological safety and delete boundary triangles
                foreach (int t in candidates)
                {
                    // process only active triangles
                    if (!tris[t].Active)
                        continue;

                    // triangle points
                    int a = tris[t].A;
                    int b = tris[t].B;
                    int c = tris[t].C;

                    // triangle edges
                    Edge eAB = new Edge(a, b);
                    Edge eBC = new Edge(b, c);
                    Edge eCA = new Edge(c, a);

                    // TODO
                    // get from edgeCounts the information how many times is each edge used
                    // how many boundary edges does the triangle have?

                    int boundaryEdges = 0;
                    boundaryEdges = CountBoundaryEdges(tris[t], edgeCounts);

                    // only one boundary edge
                    if (boundaryEdges == 1)
                    {
                        // TODO
                        // which vertex is the opposite vertex from the boundary edge? (not used in edge)
                        // if the opposite vertex is on a boundary i cannot remove this triangle (check in onBoundary)
                        // - it would pinch the boundary into a bow-tie
                        // - if it is on boundary -> continue

                        if (onBoundary[a] && onBoundary[b] && onBoundary[c]) { continue; }
                    }

                    // decrement the use of all edges
                    IncrementEdge(edgeCounts, eAB, -1);
                    IncrementEdge(edgeCounts, eBC, -1);
                    IncrementEdge(edgeCounts, eCA, -1);

                    // verify if all 3 vertices are still in at least one active edge
                    // - preventing orphan vertices
                    bool allVerticesStillUsed =
                        IsVertexInAnyEdge(a, edgeCounts) &&
                        IsVertexInAnyEdge(b, edgeCounts) &&
                        IsVertexInAnyEdge(c, edgeCounts);

                    // if it is true, i can safely remove
                    if (allVerticesStillUsed)
                    {
                        // TODO
                        // deactivate triangle
                        // points of the newly exposed edges now lie on the boundary
                        // - if any of the edges now has a count == 1 -> i need to mark its vertices in onBoundary as true
                        // mark that triangles were removed so that the loop does not stop
                        tris[t].Active = false;

                        if (edgeCounts.ContainsKey(eAB) && edgeCounts[eAB] == 1)
                        {
                            onBoundary[a] = true;
                            onBoundary[b] = true;
                            removedAny = true;
                        }
                        if (edgeCounts.ContainsKey(eBC) && edgeCounts[eBC] == 1)
                        {
                            onBoundary[c] = true;
                            onBoundary[b] = true;
                            removedAny = true;
                        }
                        if (edgeCounts.ContainsKey(eCA) && edgeCounts[eCA] == 1)
                        {
                            onBoundary[c] = true;
                            onBoundary[a] = true;
                            removedAny = true;
                        }

                    }
                    // if it is not true i need to rollback the change
                    else
                    {
                        IncrementEdge(edgeCounts, eAB, 1);
                        IncrementEdge(edgeCounts, eBC, 1);
                        IncrementEdge(edgeCounts, eCA, 1);
                    }
                }
            }

            // get resulting triangles
            var result = new List<int>();
            for (int t = 0; t < triCount; t++)
            {
                if (tris[t].Active)
                {
                    result.Add(tris[t].A);
                    result.Add(tris[t].B);
                    result.Add(tris[t].C);
                }
            }

            return result.ToArray();
        }

        /// <summary>
        /// Extracts boundary edges (edges belonging to exactly 1 surviving triangle) as line pairs.
        /// </summary>
        public static uint[] ExtractBoundaryEdges(int[] triangles)
        {
            if (triangles.Length == 0)
                return Array.Empty<uint>();

            var edgeCounts = new Dictionary<Edge, int>();
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int a = triangles[i];
                int b = triangles[i + 1];
                int c = triangles[i + 2];

                IncrementEdge(edgeCounts, new Edge(a, b), 1);
                IncrementEdge(edgeCounts, new Edge(b, c), 1);
                IncrementEdge(edgeCounts, new Edge(c, a), 1);
            }

            var lines = new List<uint>();
            foreach (var kvp in edgeCounts)
            {
                if (kvp.Value == 1)
                {
                    lines.Add((uint)kvp.Key.U);
                    lines.Add((uint)kvp.Key.V);
                }
            }

            return lines.ToArray();
        }

        private static float[] ComputeCharacteristicLengths(Vector2[] pts, int k) => pts.Select((p, i) => pts.Where((_, j) => i != j).Select(q => (p - q).Length).OrderBy(d => d).Take(k).Average()).ToArray();

        /// <summary>
        /// For a triangle t count how many boundary edges it has
        /// - boundary edges appear in the triangulation only once
        /// </summary>
        private static int CountBoundaryEdges(Triangle t, Dictionary<Edge, int> edgeCounts)
        {
            int count = 0;
            if (edgeCounts.GetValueOrDefault(new Edge(t.A, t.B), 0) == 1) count++;
            if (edgeCounts.GetValueOrDefault(new Edge(t.B, t.C), 0) == 1) count++;
            if (edgeCounts.GetValueOrDefault(new Edge(t.C, t.A), 0) == 1) count++;
            return count;
        }

        /// <summary>
        /// Check if vertex is used in any edge
        /// </summary>
        private static bool IsVertexInAnyEdge(int vertex, Dictionary<Edge, int> edgeCounts)
        {
            // go through all edges in edgeCounts
            foreach (var kvp in edgeCounts)
            {
                // is the edge used? and does it contain the vertex?
                if (kvp.Value > 0 && (kvp.Key.U == vertex || kvp.Key.V == vertex))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Increment by delta the counter in counts for an edge edge
        /// </summary>
        private static void IncrementEdge(Dictionary<Edge, int> counts, Edge edge, int delta)
        {
            int next = counts.GetValueOrDefault(edge, 0) + delta;
            // if counter is <= zero then remove entirely
            if (next <= 0)
                counts.Remove(edge);
            else
                counts[edge] = next;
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

            GL.BindVertexArray(VertexArrayObject);
            GL.LineWidth(2.0f);
            GL.DrawElements(PrimitiveType.Lines, indices.Length, DrawElementsType.UnsignedInt, 0);
            GL.BindVertexArray(0);
        }
    }
}