//I swear to you, by God's holy Gospels, and as a true man of honour, not only never to publish your discoveries,
//if you teach me them, but I also promise you, and I pledge my faith as a true Christian, to note them down in code,
//so that after my death no one will be able to understand them.

using OpenTK;
using OpenTK.Graphics.OpenGL;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

using GL = OpenTK.Graphics.OpenGL4.GL;
using EnableCap = OpenTK.Graphics.OpenGL4.EnableCap;
using ClearBufferMask = OpenTK.Graphics.OpenGL4.ClearBufferMask;
using GLControl = OpenTK.GLControl.GLControl;
using System.Security.Cryptography.Xml;
using System.DirectoryServices.ActiveDirectory;
using Microsoft.VisualBasic.ApplicationServices;
using System.Runtime.CompilerServices;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Windowing.Desktop;
using System.Windows.Forms.Layout;
using System.ComponentModel.Design;
using System.Windows.Forms.Design.Behavior;
using OpenTK.Windowing.Common;
using System.Windows.Forms.VisualStyles;
using System.Windows.Forms.Design;
using OpenTK.Graphics.GL;

using Timer = System.Windows.Forms.Timer;

namespace GLControl
{
    public partial class MainForm : Form
    {
        private Game Game;
        private Button playButton, mainMenuButton, createMapFileButton, scenarioCreatorButton, readMapFileButton;
        private TextBox successPopup;
        private ClickManager clickManager;
        private Timer formLoop;
        public MainForm()
        {
            mainForm = this;
            InitializeComponent();
        }
            
        private void MainForm_Load(object sender, EventArgs e)
        {
            Game = new Game(this);
            Game.Trigger();

            //Central click manager
            clickManager = new ClickManager();

            //Main Menu
            mainMenu.Location = new Point(0, 0);
            mainMenu.Text = "Main Menu";

            //PlayButton
            playButton = new Button();
            playButton.Size = new Size(100, 50);
            playButton.Location = new Point((mainMenu.Size.Width / 2) - (playButton.Width / 2)
                , (mainMenu.Size.Height / 2) - (playButton.Height / 2));
            playButton.Text = "START";
            mainMenu.Controls.Add(playButton);

            playButton.Click += PlayButton_Play;

            //Scenario Creator Button
            scenarioCreatorButton = new Button();
            scenarioCreatorButton.Size = new Size(100, 50);
            scenarioCreatorButton.Location = new Point((mainMenu.Size.Width / 2) - (scenarioCreatorButton.Width / 2)
                ,(mainMenu.Size.Height / 2) - (scenarioCreatorButton.Height / 2) + 55);
            scenarioCreatorButton.Text = "SCENARIO CREATOR";
            mainMenu.Controls.Add(scenarioCreatorButton);

            scenarioCreatorButton.Click += ScenarioCreator_Click;

            //Scenario Creator Menu
            scenarioCreatorMenu.Size = this.Size;
            scenarioCreatorMenu.Location = new Point(0, 0);
            scenarioCreatorMenu.Text = "Scenario Creator";
            scenarioCreatorMenu.Enabled = false;
            scenarioCreatorMenu.Visible = false;

            //Create Map File Button
            createMapFileButton = new Button();
            createMapFileButton.Size = new Size(100, 50);
            createMapFileButton.Location = new Point((scenarioCreatorMenu.Size.Width / 2) - (createMapFileButton.Width / 2)
                ,(scenarioCreatorMenu.Size.Height / 2) - (createMapFileButton.Height / 2) - 55);
            createMapFileButton.Text = "CREATE MAP FILE";
            scenarioCreatorMenu.Controls.Add((createMapFileButton));

            createMapFileButton.Click += CreateMap_Click;

            //Read Map File Button
            readMapFileButton = new Button();
            readMapFileButton.Size = new Size(100, 50);
            readMapFileButton.Location = new Point((scenarioCreatorMenu.Size.Width / 2) - (readMapFileButton.Width / 2)
                , (scenarioCreatorMenu.Size.Height / 2) - (readMapFileButton.Height / 2));
            readMapFileButton.Text = "READ MAP FILE";
            scenarioCreatorMenu.Controls.Add((readMapFileButton));

            readMapFileButton.Click += ReadMap_Click;

            //Escape Menu
            escapeMenu.Location = new Point(0, 0);
            escapeMenu.Size = new Size(this.Size.Width / 5, this.Size.Height / 3);
            escapeMenu.Text = "Escape Menu";
            escapeMenu.Visible = false;
            escapeMenu.Enabled = false;

            //Main Menu Button
            mainMenuButton = new Button();
            mainMenuButton.Size = new Size(escapeMenu.Width, 25);
            mainMenuButton.Location = new Point((escapeMenu.Size.Width / 2) - ( mainMenuButton.Width / 2)
                , (escapeMenu.Size.Height / 2) - (mainMenuButton.Height / 2));
            mainMenuButton.Text = "MAIN MENU";
            escapeMenu.Controls.Add(mainMenuButton);

            mainMenuButton.Click += MainMenuButton_Click;

            //Success popup
            successPopup = new TextBox();
            successPopup.Size = new Size(100, 100);

            //Main Form
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
            MainForm_Resize(null, EventArgs.Empty);

            //Central timer
            formLoop = new System.Windows.Forms.Timer();
            formLoop.Tick += Timer_Tick;
            formLoop.Interval = 10;
            TriggerLoop();
        }

        private void TriggerLoop()
        {
            //Enables and disables the form loop
            if (formLoop.Enabled)
                formLoop.Stop();
            else
                formLoop.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {

        }

        private void PlayButton_Play(object sender, EventArgs e)
        {
            clickManager.PlayClick();

            mainMenu.Enabled = false;
            mainMenu.Visible = false;
            Game.Trigger();
            TriggerLoop();
        }

        private void ScenarioCreator_Click(object sender, EventArgs e) 
        {
            clickManager.PlayClick();

            //Disables main menu
            mainMenu.Enabled = false;
            mainMenu.Visible = false;

            //Enables scenario creator menu
            scenarioCreatorMenu.Enabled = true;
            scenarioCreatorMenu.Visible = true;

            //Moves main menu button to here
            mainMenuButton.Size = new Size(100, 50);
            mainMenuButton.Location = new Point((scenarioCreatorMenu.Size.Width / 2) - (mainMenuButton.Width / 2)
                        , (scenarioCreatorMenu.Size.Height / 2) - (mainMenuButton.Height / 2) + 55);
            scenarioCreatorMenu.Controls.Add(mainMenuButton);
        }

        private void ReadMap_Click(object sender, EventArgs e)
        {
            if (Game.ReadUnitMap())
            {
                clickManager.PlayClick();
            }
        }

        private void CreateMap_Click(object sender, EventArgs e)
        {
            Game.CreateUnitMap();
            clickManager.PlayClick();
        }

        private void MainMenuButton_Click(object sender, EventArgs e)
        {
            clickManager.PlayClick();
            if (mainMenu.Enabled == false)
            {
                mainMenu.Enabled = true;
                mainMenu.Visible = true;

                if (escapeMenu.Enabled == true)
                {
                    escapeMenu.Enabled = false;
                    escapeMenu.Visible = false;

                    Game.Trigger();
                    TriggerLoop();
                }
                if (scenarioCreatorMenu.Enabled == true)
                {
                    scenarioCreatorMenu.Enabled = false;
                    scenarioCreatorMenu.Visible = false;
                }
            }
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Escape && mainMenu.Enabled == false && scenarioCreatorMenu.Enabled == false)
            {
                escapeMenu.Visible = !escapeMenu.Visible;
                escapeMenu.Enabled = !escapeMenu.Enabled;

                mainMenuButton.Size = new Size(escapeMenu.Width, 25);
                mainMenuButton.Location = new Point((escapeMenu.Size.Width / 2) - (mainMenuButton.Width / 2)
                    , (escapeMenu.Size.Height / 2) - (mainMenuButton.Height / 2));
                escapeMenu.Controls.Add(mainMenuButton);
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            //Resizing game
            if (Game != null)
                Game.Control_Resize(this, EventArgs.Empty);

            if (mainMenu.Enabled == true && mainMenu != null)
            {
                //Resizing main menu
                mainMenu.Size = this.Size;

                //And constituent buttons
                if (playButton != null)
                    playButton.Location = new Point((mainMenu.Size.Width / 2) - (playButton.Width / 2)
                        ,(mainMenu.Size.Height / 2) - (playButton.Height / 2));

                if (scenarioCreatorButton != null)
                    scenarioCreatorButton.Location = new Point((mainMenu.Size.Width / 2) - (scenarioCreatorButton.Width / 2)
                        ,(mainMenu.Size.Height / 2) - (scenarioCreatorButton.Height / 2) + 55);
            }

            if (scenarioCreatorMenu.Enabled == true && scenarioCreatorMenu != null)
            {
                //Resizing scenario creator menu
                scenarioCreatorMenu.Size = this.Size;

                //And constituent buttons
                if (createMapFileButton != null)
                    createMapFileButton.Location = new Point((scenarioCreatorMenu.Size.Width / 2) - (createMapFileButton.Width / 2)
                        ,(scenarioCreatorMenu.Size.Height / 2) - (createMapFileButton.Height / 2) - 55);

                if (readMapFileButton != null)
                    readMapFileButton.Location = new Point((scenarioCreatorMenu.Size.Width / 2) - (readMapFileButton.Width / 2)
                        , (scenarioCreatorMenu.Size.Height / 2) - (readMapFileButton.Height / 2));

                if (mainMenuButton != null)
                    mainMenuButton.Location = new Point((scenarioCreatorMenu.Size.Width / 2) - (mainMenuButton.Width / 2)
                        ,(scenarioCreatorMenu.Size.Height / 2) - (mainMenuButton.Height / 2) + 55);
            }
        }
    }
}
