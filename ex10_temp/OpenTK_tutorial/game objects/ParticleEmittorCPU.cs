using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using StbImageSharp;

namespace OpenTK_tutorial
{
    struct ParticleData
    {
        public float x, y, z;
        public float vx, vy, vz;
        public float l, lmax, id;

        public ParticleData(float x, float y, float z, float vx, float vy, float vz, float l, float lmax, float id)
        {
            this.x = x;
            this.y = y;
            this.z = z;

            this.vx = vx;
            this.vy = vy;
            this.vz = vz;

            this.l = l;
            this.id = id;
            this.lmax = lmax;
        }
    }


    internal class ParticleEmittorCPU : GameObject
    {
        int texture;
        public int particleCount;

        ParticleData[] data;
        float[] positionsX;
        float[] positionsY;

        public ParticleEmittorCPU(Vector3 position, int maxNum)
        {
            this.translation = position;
            this.particleCount = maxNum;

            CreateParticles(maxNum);
        }

        Vector3 computeForce(Vector3 pos)
        {
            Vector3 p = pos * 10;
            Vector3 res = new Vector3(p.X * p.X - p.Y * p.Y - 4, 2 * p.X * p.Y, 0);
            res.Normalize();
            // Vector3 res = new Vector3(0, 1, 0);
            return res;
        }

        private void CreateParticles(int n)
        {

            // positions - original positions of particles
            // ATTENTION!! we only have 2500 particles per one grid
            // randomize particle positions

            Random rn = new Random();
            data = new ParticleData[n];
            positionsX = new float[n];
            positionsY = new float[n];

            // for each particle
            // - life = random(0, 100)
            // - max life = random(50, 100)
            // - position = (positionsX, positionsY) + translation
            // - id = i
            // - force = computeForce()
            for (int i = 0; i < data.Length; ++i)
            {
                positionsX[i] = 5 * (rn.NextSingle() - 0.5f);
                positionsY[i] = 5 * (rn.NextSingle() - 0.5f);

                data[i].l = rn.Next(100);
                data[i].lmax = 50 + rn.Next(50);
                data[i].x = positionsX[i];
                data[i].y = positionsY[i];
                data[i].z = 0;
                data[i].id = i;
                var d_velocity = computeForce(new Vector3(data[i].x, data[i].y, data[i].z));
                data[i].vx = d_velocity.X;
                data[i].vy = d_velocity.Y;
            }

            // make sure to either prewarm the simulation or spawn first wave of particles during the run of the simulation
            if (true)
            {
                for (int i = 0; i < 50; ++i)
                {
                    Update();
                }
            }
        }

        public void Update()
        {
            // go through all particles
            // if particle dead (life <= 0) -> respawn at its starting position
            // update their properties (life, position, force)
            // ATTENTION!! ParticleData is a struct! -> ParticleData curr = data[i] creates a copy !!

            float dt = 0.01f;

            for (int i = 0; i < particleCount; ++i)
            {
                if (data[i].l <= 0)
                {
                    data[i].l = data[i].lmax;
                    data[i].x = positionsX[i];
                    data[i].y = positionsY[i];
                    var d_vel= computeForce(new Vector3(data[i].x, data[i].y, data[i].z));
                    data[i].vx = d_vel.X;
                    data[i].vy = d_vel.Y;
                }

                data[i].l -= 1;
                data[i].x += dt * data[i].vx;
                data[i].y += dt * data[i].vy;
                data[i].z += dt * data[i].vz;
                var d_velocity = computeForce(new Vector3(data[i].x, data[i].y, data[i].z));
                data[i].vx = d_velocity.X;
                data[i].vy = d_velocity.Y;
                data[i].vz = d_velocity.Z;
            }

        }

        public override void Initialize()
        {
            // send data to graphics card
            // data will be updated -> use buffer sub data

            VertexBufferObject = GL.GenBuffer();
            VertexArrayObject = GL.GenVertexArray();

            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, data.Length * 9 * sizeof(float), 0, BufferUsageHint.DynamicDraw);
            GL.BufferSubData(BufferTarget.ArrayBuffer, 0, data.Length * 9 * sizeof(float), data);

            GL.BindVertexArray(VertexArrayObject);
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 9 * sizeof(float), 0);
            GL.EnableVertexAttribArray(1);
            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 9 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(2);
            GL.VertexAttribPointer(2, 1, VertexAttribPointerType.Float, false, 9 * sizeof(float), 6 * sizeof(float));
            GL.EnableVertexAttribArray(3);
            GL.VertexAttribPointer(3, 1, VertexAttribPointerType.Float, false, 9 * sizeof(float), 8 * sizeof(float));
            GL.EnableVertexAttribArray(4);
            GL.VertexAttribPointer(4, 1, VertexAttribPointerType.Float, false, 9 * sizeof(float), 7 * sizeof(float));

            // load texture
            texture = GL.GenTexture();
            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, texture);

            using (var stream = File.OpenRead("Models/particle.jpg")) {
                ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
                GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, image.Width, image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);

                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
                GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);

                GL.BindTexture(TextureTarget.Texture2D, 0);
            }
        }

        public override void Draw(ShaderProgram shader)
        {
            // draw points using shader program

            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, texture);

            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.BufferSubData(BufferTarget.ArrayBuffer, 0, data.Length * 9 * sizeof(float), data);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);

            shader.Use();
            GL.BindVertexArray(VertexArrayObject);
            GL.PointSize(5);
            GL.DrawArrays(PrimitiveType.Points, 0, particleCount);
        }

    }
}
