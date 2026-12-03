using Apg_ex.Excercises.Ex09;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace OpenTK_tutorial
{
    /// <summary>
    /// Main game window
    /// </summary>
    public class Game : GameWindow
    {
        // projection matrix
        Matrix4 projection;
        // view matrix
        Matrix4 view;
        // camera rotation
        private float angle;
        private Matrix4 rot = Matrix4.Identity;
        // camera position
        Vector3 camPos;
        // camera up
        Vector3 up;


        // ---------------------------
        //          Excercises
        Exercise09 ex09;
        // ---------------------------

        public Game(int width, int height, string title) : base(GameWindowSettings.Default, new NativeWindowSettings() { ClientSize = (width, height), Title = title })
        {
            Console.WriteLine(GL.GetError());
        }

        protected override void OnLoad()
        {
            base.OnLoad();
            GL.ClearColor(0.22f, 0.22f, 0.22f, 1.0f);
            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            // create excercieses
            ex09 = new Exercise09(ClientSize.X, ClientSize.Y);

            // perspective projection
            camPos = new Vector3(0f, 0f, 3f); 
            up = Vector3.UnitY;

            ex09.camPos = camPos;

            view = Matrix4.LookAt(camPos, Vector3.Zero, up);
            projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(55f), (float)ClientSize.X / ClientSize.Y, 1.0f, 100.0f);
        }

        /// <summary>
        /// When window is resized
        /// </summary>
        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);
            GL.Viewport(0, 0, e.Width, e.Height);

            // client size changed! view/projection matrices need to reflect that
            projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(55f), (float)ClientSize.X / ClientSize.Y, 1.0f, 100.0f);
            // changes that happen in excercises based on client size go here >>
            ex09.ChangeSize(ClientSize.X, ClientSize.Y);
        }

        /// <summary>
        /// When frame is updated
        /// - check for input
        /// </summary>
        /// <param name="args"></param>
        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            // esape
            if (KeyboardState.IsKeyDown(Keys.Escape))
            {
                ex09.Escape();
                Close();
            }

            if (KeyboardState.IsKeyDown(Keys.R))
            {
                RotateCamera((float)args.Time);
            }

            if (KeyboardState.IsKeyDown(Keys.W))
            {
                MoveCamera((float)-args.Time);
            }
            if (KeyboardState.IsKeyDown(Keys.S))
            {
                MoveCamera((float)args.Time);
            }
        }

        void MoveCamera(float deltaTime)
        {
            camPos = new Vector3(camPos.X, camPos.Y, (float)(camPos.Z + deltaTime * 5));
            Vector3 camPosRotated = (rot * new Vector4(camPos, 1)).Xyz;
            Vector3 upRotated = (rot * new Vector4(up, 1)).Xyz;

            ex09.camPos = camPosRotated;

            view = Matrix4.LookAt(camPosRotated, Vector3.Zero, upRotated);
            projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(55f), (float)ClientSize.X / ClientSize.Y, 1.0f, 100.0f);

        }

        void RotateCamera(float deltaTime)
        {
            angle += deltaTime * 0.5f;
            angle %= (float)(2 * Math.PI);
            rot = Matrix4.CreateRotationY(-angle); 

            Vector3 camPosRotated = (rot * new Vector4(camPos, 1)).Xyz;
            Vector3 upRotated = (rot * new Vector4(up, 1)).Xyz;

            ex09.camPos = camPosRotated;

            view = Matrix4.LookAt(camPosRotated, Vector3.Zero, upRotated);
            projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(55f), (float)ClientSize.X / ClientSize.Y, 1.0f, 100.0f);
        }

        /// <summary>
        /// Render one frame
        /// </summary>
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            RenderScene();
            SwapBuffers();
        }

        /// <summary>
        /// Render the scene
        /// </summary>
        private void RenderScene()
        {
            ex09.Draw(view, projection);
        }

    }
}