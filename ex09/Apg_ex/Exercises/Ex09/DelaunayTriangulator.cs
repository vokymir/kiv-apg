using OpenTK.Mathematics;

namespace Apg_ex.Exercises.Ex09
{
    public class DelaunayTriangulation
    {
        /// <summary>
        /// Computes 2D Delaunay triangulation directly from a PointCloud.
        /// </summary>
        public static int[] Triangulate(PointCloud cloud)
        {
            return Triangulate(cloud.Vertices);
        }

        /// <summary>
        /// Computes 2D Delaunay triangulation (in xy plane) and returns triangle indices (3 per triangle)
        /// Uses Bowyer–Watson incremental algorithm
        /// </summary>
        public static int[] Triangulate(float[] vertices)
        {
            // is there enough vertices
            int pointCount = vertices.Length / 3;
            if (pointCount < 3)
                return Array.Empty<int>();

            // extract 2D points and bounding box
            var points = new List<Vector2>(pointCount + 3);
            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;
            for (int i = 0; i < pointCount; i++)
            {
                float x = vertices[3 * i + 0];
                float y = vertices[3 * i + 1];
                points.Add(new Vector2(x, y));

                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
            }

            // size of point cloud
            float dx = maxX - minX;
            float dy = maxY - minY;
            float deltaMax = MathF.Max(dx, dy);

            // center
            float midX = (minX + maxX) * 0.5f;
            float midY = (minY + maxY) * 0.5f;

            // build a super triangle that encompasses the whole point cloud
            int st0 = points.Count;
            int st1 = points.Count + 1;
            int st2 = points.Count + 2;

            points.Add(new Vector2(midX - 20f * deltaMax, midY - deltaMax));
            points.Add(new Vector2(midX, midY + 20f * deltaMax));
            points.Add(new Vector2(midX + 20f * deltaMax, midY - deltaMax));

            var triangles = new List<Triangle> { new Triangle(st0, st1, st2) };

            // insert points one by one
            for (int i = 0; i < pointCount; i++)
            {
                Vector2 p = points[i];

                // triangles to edit
                var badTriangles = new List<Triangle>();

                // test if point is in circumference of each triangle -> violates the delaunay condition
                foreach (var t in triangles)
                {
                    if (IsPointInCircumcircle(p, points[t.A], points[t.B], points[t.C]))
                        badTriangles.Add(t);
                }

                // all edges of bad triangles
                // - "interior" edges will have count 2, "boundary" count 1
                var edgeCounts = new Dictionary<Edge, int>();
                foreach (var t in badTriangles)
                {
                    AddEdge(edgeCounts, new Edge(t.A, t.B));
                    AddEdge(edgeCounts, new Edge(t.B, t.C));
                    AddEdge(edgeCounts, new Edge(t.C, t.A));
                }

                // remove all bad triangles from delaunay triangulation
                triangles.RemoveAll(t => badTriangles.Contains(t));

                // create new triangles
                // - to boundary edges add the interior point to create a new triangle fan
                foreach (var kvp in edgeCounts)
                {
                    if (kvp.Value == 1)
                        triangles.Add(new Triangle(kvp.Key.U, kvp.Key.V, i));
                }
            }

            // remove the super triangle
            triangles.RemoveAll(t =>
                t.A >= pointCount || t.B >= pointCount || t.C >= pointCount);

            // create indices array
            var indices = new int[triangles.Count * 3];
            for (int i = 0; i < triangles.Count; i++)
            {
                indices[3 * i + 0] = triangles[i].A;
                indices[3 * i + 1] = triangles[i].B;
                indices[3 * i + 2] = triangles[i].C;
            }

            return indices;
        }

        /// <summary>
        /// Converts triangle indices (3 per triangle) into line segment indices (2 per edge)
        /// </summary>
        public static uint[] ExtractWireframeEdges(int[] triangleIndices)
        {
            // get all unique edges
            var uniqueEdges = new HashSet<Edge>();
            for (int i = 0; i < triangleIndices.Length; i += 3)
            {
                int a = triangleIndices[i];
                int b = triangleIndices[i + 1];
                int c = triangleIndices[i + 2];

                uniqueEdges.Add(new Edge(a, b));
                uniqueEdges.Add(new Edge(b, c));
                uniqueEdges.Add(new Edge(c, a));
            }

            // create line segment indices
            var lineIndices = new uint[uniqueEdges.Count * 2];
            int idx = 0;
            foreach (var edge in uniqueEdges)
            {
                lineIndices[idx++] = (uint)edge.U;
                lineIndices[idx++] = (uint)edge.V;
            }

            return lineIndices;
        }

        /// <summary>
        /// Add to dictionary
        /// - dictionary contains counters how many times the same key was added
        /// </summary>
        private static void AddEdge(Dictionary<Edge, int> counts, Edge e)
        {
            counts[e] = counts.TryGetValue(e, out int c) ? c + 1 : 1;
        }

        /// <summary>
        /// Test if point p is in circumference of triangle abc
        /// </summary>
        private static bool IsPointInCircumcircle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            double cross = (double)(b.X - a.X) * (c.Y - a.Y) - (double)(b.Y - a.Y) * (c.X - a.X);
            if (Math.Abs(cross) < 1e-12) return false;
            if (cross < 0) (b, c) = (c, b);

            double ax = (double)a.X - p.X, ay = (double)a.Y - p.Y;
            double bx = (double)b.X - p.X, by = (double)b.Y - p.Y;
            double cx = (double)c.X - p.X, cy = (double)c.Y - p.Y;

            double det =
                (ax * ax + ay * ay) * (bx * cy - cx * by) -
                (bx * bx + by * by) * (ax * cy - cx * ay) +
                (cx * cx + cy * cy) * (ax * by - bx * ay);

            return det > 1e-12;
        }
    }
}