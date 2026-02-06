using Microsoft.VisualBasic.Devices;
using Microsoft.Win32;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.WinForms;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace GLControl
{
    public partial class Form1 : Form
    {
        private readonly float[] vertices =
{
             // Position          Normal
            -0.5f, -0.5f, -0.5f,  0.0f,  0.0f, -1.0f, // Front face
             0.5f, -0.5f, -0.5f,  0.0f,  0.0f, -1.0f,
             0.5f,  0.5f, -0.5f,  0.0f,  0.0f, -1.0f,
             0.5f,  0.5f, -0.5f,  0.0f,  0.0f, -1.0f,
            -0.5f,  0.5f, -0.5f,  0.0f,  0.0f, -1.0f,
            -0.5f, -0.5f, -0.5f,  0.0f,  0.0f, -1.0f,

            -0.5f, -0.5f,  0.5f,  0.0f,  0.0f,  1.0f, // Back face
             0.5f, -0.5f,  0.5f,  0.0f,  0.0f,  1.0f,
             0.5f,  0.5f,  0.5f,  0.0f,  0.0f,  1.0f,
             0.5f,  0.5f,  0.5f,  0.0f,  0.0f,  1.0f,
            -0.5f,  0.5f,  0.5f,  0.0f,  0.0f,  1.0f,
            -0.5f, -0.5f,  0.5f,  0.0f,  0.0f,  1.0f,

            -0.5f,  0.5f,  0.5f, -1.0f,  0.0f,  0.0f, // Left face
            -0.5f,  0.5f, -0.5f, -1.0f,  0.0f,  0.0f,
            -0.5f, -0.5f, -0.5f, -1.0f,  0.0f,  0.0f,
            -0.5f, -0.5f, -0.5f, -1.0f,  0.0f,  0.0f,
            -0.5f, -0.5f,  0.5f, -1.0f,  0.0f,  0.0f,
            -0.5f,  0.5f,  0.5f, -1.0f,  0.0f,  0.0f,

             0.5f,  0.5f,  0.5f,  1.0f,  0.0f,  0.0f, // Right face
             0.5f,  0.5f, -0.5f,  1.0f,  0.0f,  0.0f,
             0.5f, -0.5f, -0.5f,  1.0f,  0.0f,  0.0f,
             0.5f, -0.5f, -0.5f,  1.0f,  0.0f,  0.0f,
             0.5f, -0.5f,  0.5f,  1.0f,  0.0f,  0.0f,
             0.5f,  0.5f,  0.5f,  1.0f,  0.0f,  0.0f,

            -0.5f, -0.5f, -0.5f,  0.0f, -1.0f,  0.0f, // Bottom face
             0.5f, -0.5f, -0.5f,  0.0f, -1.0f,  0.0f,
             0.5f, -0.5f,  0.5f,  0.0f, -1.0f,  0.0f,
             0.5f, -0.5f,  0.5f,  0.0f, -1.0f,  0.0f,
            -0.5f, -0.5f,  0.5f,  0.0f, -1.0f,  0.0f,
            -0.5f, -0.5f, -0.5f,  0.0f, -1.0f,  0.0f,

            -0.5f,  0.5f, -0.5f,  0.0f,  1.0f,  0.0f, // Top face
             0.5f,  0.5f, -0.5f,  0.0f,  1.0f,  0.0f,
             0.5f,  0.5f,  0.5f,  0.0f,  1.0f,  0.0f,
             0.5f,  0.5f,  0.5f,  0.0f,  1.0f,  0.0f,
            -0.5f,  0.5f,  0.5f,  0.0f,  1.0f,  0.0f,
            -0.5f,  0.5f, -0.5f,  0.0f,  1.0f,  0.0f
        };

        int VBO, modelVAO, lampVAO;
        double time;
        int delta;
        bool firstTime, rightClicked;

        private static Shader defaultShader, lightingShader;
        private static Camera camera;
        private System.Windows.Forms.Timer _timer;
        private Model testMesh;

        private Vector3 lastDrag;
        Vector3 lightPos = new Vector3(1.2f, 1.0f, 2.0f);

        public Form1()
        {
            defaultShader = new Shader("Shaders/shader.vert", "Shaders/shader.frag");
            lightingShader = new Shader("Shaders/shader.vert", "Shaders/lightShader.frag");

            camera = new Camera(Vector3.UnitZ * 3, Math.Max(glControl1.ClientSize.Width, 1) / Math.Max((float)glControl1.ClientSize.Height, 1));

            InitializeComponent();
        }

        public static Shader DefaultShader { get { return defaultShader; } }
        public static Shader LightingShader { get { return lightingShader; } }
        public static Camera Camera { get { return camera; } }

        private void glControl1_Load(object? sender, EventArgs e)
        {

            glControl1.Paint += glControl1_paint;
            glControl1.Resize += glControl1_resize;
            glControl1.MouseWheel += on_scroll;

            _timer = new System.Windows.Forms.Timer();
            _timer.Tick += timer_tick;
            _timer.Interval = 10;
            _timer.Start();



            glControl1_resize(glControl1, EventArgs.Empty);

            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
            GL.Enable(EnableCap.DepthTest);

            VBO = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VBO);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StreamDraw);

            modelVAO = GL.GenVertexArray();
            GL.BindVertexArray(modelVAO);
            var vertexLocation = lightingShader.GetAttribLocation("aPos");
            GL.EnableVertexAttribArray(vertexLocation);
            GL.VertexAttribPointer(vertexLocation, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
            var normalLocation = lightingShader.GetAttribLocation("aNormal");
            GL.EnableVertexAttribArray(normalLocation);
            GL.VertexAttribPointer(normalLocation, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));

            lampVAO = GL.GenVertexArray();
            GL.BindVertexArray(lampVAO);
            vertexLocation = defaultShader.GetAttribLocation("aPos");
            GL.EnableVertexAttribArray(vertexLocation);
            GL.VertexAttribPointer(vertexLocation, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
        }

        private void on_scroll(object sender, MouseEventArgs e)
        {
            delta = e.Delta;
            float mult = 1.25f;
            camera.FOV -= (delta / 120) * mult;
        }

        private void timer_tick(object sender, EventArgs e)
        {
            const float DELTA_TIME = 1 / 50f;
            time += 180 * DELTA_TIME;
            Render();
        }

        private void glControl1_resize(object? sender, EventArgs e)
        {
            glControl1.MakeCurrent();
            if (glControl1.ClientSize.Height == 0)
                glControl1.ClientSize = new System.Drawing.Size(glControl1.ClientSize.Width, 1);
            GL.Viewport(0, 0, glControl1.ClientSize.Width, glControl1.ClientSize.Height);

            if (camera != null)
                camera.AspectRatio = Math.Max(glControl1.ClientSize.Width, 1) / (float)Math.Max(glControl1.ClientSize.Height, 1);
        }

        private void form1_resize(object sender, EventArgs e)
        {
            glControl1.ClientSize = Size;
            glControl1_resize(glControl1, EventArgs.Empty);
        }
        private void glControl1_paint(object sender, PaintEventArgs e)
        {
            Render();
        }

        private void Render()
        {
            try
            {
                glControl1.MakeCurrent();
            }
            catch (Exception)
            {
                throw;
            }

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            MouseDragging();

            GL.BindVertexArray(modelVAO);
            lightingShader.Use();

            var transform = Matrix4.Identity * Matrix4.CreateRotationX((float)MathHelper.DegreesToRadians(time / 2));
            lightingShader.SetMatrix4("model", transform);
            lightingShader.SetMatrix4("view", camera.GetViewMatrix());
            lightingShader.SetMatrix4("projection", camera.GetProjectionMatrix());

            lightingShader.SetVector3("objectColor", new Vector3(1.0f, 0.5f, 0.31f));
            lightingShader.SetVector3("lightColor", new Vector3(1.0f, 1.0f, 1.0f));
            lightingShader.SetVector3("lightPos", lightPos);
            lightingShader.SetVector3("viewPos", camera.Position);

            GL.DrawArrays(PrimitiveType.Triangles, 0, 36);

            GL.BindVertexArray(lampVAO);
            defaultShader.Use();
            transform = Matrix4.CreateScale(0.2f) * Matrix4.CreateTranslation(lightPos);
            defaultShader.SetMatrix4("model", transform);
            defaultShader.SetMatrix4("view", camera.GetViewMatrix());
            defaultShader.SetMatrix4("projection", camera.GetProjectionMatrix());

            GL.DrawArrays(PrimitiveType.Triangles, 0, 36);

            glControl1.SwapBuffers();
        }

        private void MouseDragging()
        {
            label1.Text = $"{firstTime}";
            #region mouse dragging
            if (rightClicked)
            {
                var medium = PointToClient(MousePosition);
                var clientCursor = new Vector3(medium.X, medium.Y, 0);

                var cursorVec = ClientToClip(clientCursor);
                
                var delta = cursorVec - lastDrag;
                camera.Position += delta;
                //label1.Text = $"mouse: {clientCursor} lastdrag: {lastDrag} position Vector: {positionVector} cleanedVector {cleanedVector}";
                //drags the world at a distance relative to how far the user is zoomed in

                lastDrag = ClientToClip(clientCursor);
                //var mouseVec = new Vector3(2 * (MousePosition.X / Size.X) - 1, (2 * (MousePosition.Y / Size.Y) - 1) * -1, 0f) old mouse vector calculation incase i need it;
            }
            #endregion
        }

        private Vector3 ClientToClip(Vector3 input)
        {
            Vector3 result = new Vector3();
            result.Z = 0;
            result.X = -2 * input.X / (float)glControl1.ClientSize.Width - 1;
            result.Y = 2 * input.Y / (float)glControl1.ClientSize.Height - 1;
            return result;
        }

        private void form1_unload(object sender, FormClosedEventArgs e)
        {
            lightingShader.Dispose();
            defaultShader.Dispose();
        }
        private void glControl1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void glControl1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                rightClicked = true;
                firstTime = false;
                var medium = PointToClient(MousePosition);
                var clientCursor = new Vector3(medium.X, medium.Y, 0);
                lastDrag = ClientToClip(clientCursor);
            }
        }
            
        private void glControl1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                rightClicked = false;
                firstTime = true;
            }
        }
    }
}