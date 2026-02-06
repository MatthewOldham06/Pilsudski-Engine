using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using Timer = System.Windows.Forms.Timer;

namespace GLControl
{
    public class Engine
    {
        //public static List<string> ErrorList = new List<string>();
        public static ListBox ErrorList;

        //Public get and private set so that they can be accessed throughout the engine and game
        //But have no need to be reset after initialisation
        public static Camera Camera { get; private set; }
        public static Shader Shader { get; private set; }
        public OpenTK.GLControl.GLControl OpenGLControl { get; private set; }
        
        public Form MainForm;
        private Timer timer;

        private bool active = true;
        public Engine(Form mainForm)
        {
            //Creating GLControl
            OpenGLControl = new OpenTK.GLControl.GLControl();

            //Setting up it's paramaters (GL version 3.3.3, flags)
            OpenGLControl.APIVersion = new Version(3, 3, 3);
            OpenGLControl.Flags = OpenTK.Windowing.Common.ContextFlags.ForwardCompatible;
            OpenGLControl.Location = new Point(0, 0);
            OpenGLControl.Size = mainForm.Size;

            //Adding it to the forms controls
            mainForm.Controls.Add(OpenGLControl);

            this.MainForm = mainForm;
            Initialise();
        }

        private void Initialise()
        {
            //Binding the controls events
            OpenGLControl.Resize += Control_Resize;
            MainForm.FormClosed += Control_Unload;
            MainForm.KeyPreview = true;
            MainForm.KeyDown += Control_KeyDown;

            //Creating the camera and shader
            Shader = CreateShader();
            Camera = CreateCamera();

            ErrorList = MainForm.Controls.Find("errorList", true).FirstOrDefault() as ListBox;
            ErrorList.Visible = false;
            ErrorList.Location = new Point(0, 0);
            ErrorList.BringToFront();

            //Start method, to be overwritted by developer
            Start();

            //Final setting up
            GL.Enable(EnableCap.DepthTest);
            GL.Disable(EnableCap.CullFace);

            //Making sure the control sizes correctly on start
            Control_Resize(this, EventArgs.Empty);

            //Setting up the render process
            MainForm.Paint += Form_Paint;
            timer = new System.Windows.Forms.Timer();
            timer.Tick += Timer_Tick;
            timer.Interval = 10;
            timer.Start();
        }

        public void Trigger()
        {
            active = !active;
            if (active)
            {
                timer.Start();
                OpenGLControl.Visible = true;
            }
            if (!active)
            {
                timer.Stop();
                OpenGLControl.Visible = false;
            }
        }

        #region Control Events
        public void Control_Resize(object sender, EventArgs e)
        {
            OpenGLControl.MakeCurrent();

            //Setting the control's size as equal to the form
            OpenGLControl.ClientSize = MainForm.Size;

            //Giving the size a minimum 
            if (OpenGLControl.ClientSize.Height == 0)
                OpenGLControl.ClientSize = new Size(OpenGLControl.ClientSize.Width, 1);

            //Setting the GL viewport
            GL.Viewport(0, 0, OpenGLControl.ClientSize.Width, OpenGLControl.ClientSize.Height);

            //If the camera exists, making sure it's aspect ration is correct
            if (Camera != null)
                Camera.AspectRatio = Math.Max(OpenGLControl.ClientSize.Width, 1) / Math.Max((float)OpenGLControl.ClientSize.Height, 1);
        }
        private void Control_Unload(object sender, EventArgs e)
        {
            //Freeing up resources used by OpenTK
            Shader.Dispose();
            OpenGLControl.Dispose();
        }

        private void Control_KeyDown(object sender, KeyEventArgs e)
        {
            //Activating / decativating the error list with F3
            if (e.KeyCode == Keys.F3)
                ErrorList.Visible = !ErrorList.Visible;
        }
        #endregion

        #region Virtual Voids
        public virtual void Start() { } //Intended to be overwritted by developer

        public virtual Shader CreateShader()
        {
            //Virtual as it's able to be overwritted by developer
            return new Shader("Shaders/shader.vert", "Shaders/lightShader.frag");
        }
        public virtual Camera CreateCamera()
        {
            //Virtual as it's able to be overwritted by developer
            return new Camera(Vector3.UnitZ * 3, Math.Max(OpenGLControl.ClientSize.Width, 1) / Math.Max((float)OpenGLControl.ClientSize.Height, 1));
        }
        #endregion

        #region Rendering
        private void Timer_Tick(object sneder, EventArgs e)
        {
            Render();
        }
        private void Form_Paint(object sender, EventArgs e)
        {
            Render();
        }
        private void Render()
        {
            //Making the context current, sometimes this can fail which is why a try catch is needed
            try
            {
                OpenGLControl.MakeCurrent();
            }
            catch (Exception exception)
            {
                ErrorList.Items.Add($"Failed in render section {exception}");
            }

            //Essential rendering operations that the developer doesnt need to see
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            //To be overwritten by developer
            Update();

            OpenGLControl.SwapBuffers();
        }
        public virtual void Update() { }
        #endregion
    }
}
