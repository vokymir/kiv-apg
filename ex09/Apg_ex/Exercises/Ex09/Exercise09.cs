using Apg_ex.Exercises.Ex09;
using Apg_ex.Shaders;
using KPGBase.Exercises;
using OpenTK.Mathematics;
using OpenTK_tutorial.Objects;

namespace Apg_ex.Excercises.Ex09
{
    internal class Exercise09 : BasicExercise
    {
        public Vector3 camPos;

        private PointCloud cloud;
        private AlphaShape alphaShape;
        private DelaunayCarving delaunayCarving;
        private Square plane;

        public Exercise09(int width, int height) : base(width, height)
        {
            shader = new PointcloudShader("Shaders/pointcloud_shader.vert", "Shaders/pointcloud_shader.frag");

            // 1. Load the point cloud
            cloud = new PointCloud(new Vector3(1f), Vector3.Zero, Vector3.Zero, "Models/sample_C.txt");
            cloud.Initialize();

            // 2. Compute Delaunay triangulation
            int[] triangles = DelaunayTriangulation.Triangulate(cloud);

            // 3. Pass triangles into AlphaShape (set boundaryOnly: false to draw interior alpha-triangles too)
            alphaShape = new AlphaShape(
                cloud,
                triangles,
                alpha: 0.25f,
                lineColor: new Vector3(1.0f, 0.35f, 0.1f),
                boundaryOnly: false);
            alphaShape.Initialize();

            // 3. Pass triangles into AlphaShape (set boundaryOnly: false to draw interior alpha-triangles too)
            delaunayCarving = new DelaunayCarving(
                cloud,
                triangles,
                lineColor: new Vector3(1.0f, 0.35f, 0.1f),
                boundaryOnly: false);
            delaunayCarving.Initialize();

            plane = new Square(new Vector3(-1, -1, 0), new Vector3(0, 0, 0), new Vector3(2, 2, 1));
            plane.Initialize();
        }

        public override void ChangeSize(int x, int y)
        {
            base.ChangeSize(x, y);
        }

        internal void Draw(Matrix4 view, Matrix4 projection)
        {
            ClearImage();

            shader.Use();
            ((PointcloudShader)shader).SetUniforms(view, projection, camPos);

            cloud.Draw(shader);
            alphaShape.Draw(shader);
            // delaunayCarving.Draw(shader);
        }
    }
}