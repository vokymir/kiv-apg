using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace OpenTK_tutorial
{
    public class Game : GameWindow
    {
        float azimuth, zenith;
        float zMove;

        Matrix4 projection;
        Matrix4 view;

        ParticleEmittorCPU emittor;
        RenderShader renderShader;
        GeomRenderShader geomRenderShader;

        public Game(int width, int height, string title) : base(GameWindowSettings.Default, new NativeWindowSettings() { ClientSize = (width, height), Title = title })
        {
            UpdateFrequency = 10;

        }

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0.22f, 0.22f, 0.22f, 1.0f);
            GL.Enable(EnableCap.DepthTest);

            // emittorGPU = new ParticleEmittorGPU(new Vector3(0, 0, 0), 1000);
            // emittorGPU.Initialize();

            emittor = new ParticleEmittorCPU(new Vector3(0, 0, 0), 2500 * 3);
            emittor.Initialize();

            renderShader = new RenderShader("shaders/render_shader.vert", "shaders/render_shader.frag");
            geomRenderShader = new GeomRenderShader("shaders/geomRender_shader.vert", "shaders/geomRender_shader.frag", "shaders/geomRender_shader.geom");

            projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(90.0f), (float)ClientSize.X / (float)ClientSize.Y, 0.1f, 100.0f);
            zMove = -2;
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);
            GL.Viewport(0, 0, e.Width, e.Height);

            float ratio = (float)ClientSize.X / (float)ClientSize.Y;
            projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(90.0f), ratio, 0.1f, 100.0f);
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            if (KeyboardState.IsKeyDown(Keys.Escape))
            {
                geomRenderShader.Dispose();
                renderShader.Dispose();
                Close();
            }
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            view = Matrix4.CreateTranslation(0.0f, 0.0f, zMove);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit | ClearBufferMask.StencilBufferBit);
            GL.Viewport(0, 0, ClientSize.X, ClientSize.Y);
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit | ClearBufferMask.StencilBufferBit);
            GL.Viewport(0, 0, ClientSize.X, ClientSize.Y);

            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.Src1Alpha, BlendingFactor.OneMinusSrcAlpha);

            emittor.Update();

            // RenderAsPoints();
             RenderUsingGeomShader();

            GL.Disable(EnableCap.Blend);
            
            SwapBuffers();
        }

        private void RenderAsPoints()
        {
            renderShader.Use();
            renderShader.SetUniforms(view, projection);
            emittor.Draw(renderShader);
        }

        private void RenderUsingGeomShader()
        {
            geomRenderShader.Use();
            geomRenderShader.SetUniforms(view, projection);
            emittor.Draw(geomRenderShader);
        }
    }
}