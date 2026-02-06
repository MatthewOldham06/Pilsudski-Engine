using Microsoft.VisualBasic.Devices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

using Tile = GLControl.Map.Tile;

namespace GLControl
{
    public class Game : Engine
    {
        private Model testModel;
        private Model unitModel, enemyUnitModel;
        private Model combatModel;
        private Model org;
        private Model plainsTileModel, forestTileModel, riverTileModel, seaTileModel, cityTileModel, noEntryTileModel;

        private Map map;
        private Control formControl;
        private Unit selectedUnit;

        private List<TileDraw> tileDraw;
        private List<Unit> units;
        private List<Unit> enemyUnits;
        private List<Combat> combats;

        private Vector3 lastDrag;
        private Matrix4 unitSize;

        private bool mouseDrag;
        private bool unitSelected;

        public Game(Form mainForm) : base(mainForm) 
        {
            formControl = MainForm.Controls[0];

            unitSelected = false;
        }
        public override void Start()
        {
            //Loading models
            testModel = new Model("Models/ModelFiles/map.txt");
            unitModel = new Model("Models/ModelFiles/model.txt");
            enemyUnitModel = new Model("Models/ModelFiles/enemyUnit.txt");

            org = new Model("Models/ModelFiles/org.txt");
            combatModel = new Model("Models/ModelFIles/combat.txt");

            plainsTileModel = new Model("Models/ModelFiles/Tiles/plains.txt");
            forestTileModel = new Model("Models/ModelFiles/Tiles/forest.txt");
            riverTileModel = new Model("Models/ModelFiles/Tiles/river.txt");
            seaTileModel = new Model("Models/ModelFiles/Tiles/sea.txt");
            cityTileModel = new Model("Models/ModelFiles/Tiles/city.txt");
            noEntryTileModel = new Model("Models/ModelFiles/Tiles/noEntry.txt");

            //Loading map
            map = new Map("Textures/crimeaTileMap.png", testModel);
            map.UpdateTiles(Matrix4.CreateScale(2.5f) * Matrix4.CreateScale(2.21f, 1.0f, 1.0f));

            //Setting base unit attributes
            units = new List<Unit>();
            enemyUnits = new List<Unit>();
            unitSize = Matrix4.CreateScale(0.05f) * Matrix4.CreateScale(1.4988f, 1, 1);

            //Setting up events
            OpenGLControl.MouseClick += OnClick;
            OpenGLControl.MouseDown += MouseDown;
            OpenGLControl.MouseUp += MouseUp;
            OpenGLControl.MouseWheel += OnScroll;

            //Setting up initial positions

            //List of models to draw
            List<TileDraw> drawList = new List<TileDraw>();
            this.tileDraw = drawList;

            //Drawing each tile
            foreach (Tile tile in map.GetTileMap())
            {
                //Setting the tiles terrain so it knows which tile to draw
                TileDraw current = new TileDraw();
                current.terrainIndex = tile.TerrainIndex;

                //Setting tiles transformation
                Matrix4 transformation = Matrix4.CreateScale(0.1f) * Maths.CreateTranslationMatrix(new Vector3(0, 0, -0.01f), tile.GetWorldPosition());
                current.transformation = transformation;

                //adding it to the draw list
                drawList.Add(current);
            }

            //Initialising combat list
            combats = new List<Combat>();
        }

        struct TileDraw
        {
            public int terrainIndex;
            public Matrix4 transformation;
        }

        public override void Update()
        {
            if (mouseDrag)
                MouseDragging();

            //Updating each unit
            for (int j = 0; j < units.Count(); j++)
            {
                Unit unit = units[j];
                //Drawing each unit onto the map
                Matrix4 unitTransformation = unitSize * Maths.CreateTranslationMatrix(new Vector3(0, 0, 0), unit.GetWorldPosition())
                    * Matrix4.CreateTranslation(0, 0, 0.1f);
                unit.GetModel().Draw(unitTransformation);

                for (int i = 0; i < unit.GetOrg(); i++)
                {
                    Vector3 offest = new Vector3(unit.GetWorldPosition().X - (0.05f - ((float)i / 40)), unit.GetWorldPosition().Y + 0.075f, 0);
                    Matrix4 orgTrans = Matrix4.CreateScale(0.01f) *
                        Maths.CreateTranslationMatrix(new Vector3(0, 0, 0), offest) *
                        Matrix4.CreateTranslation(0, 0, 0.1f);
                    org.Draw(orgTrans);
                }

                //Completing each units next move for A*
                if (unit.GetMoveQueue().Count != 0)
                {
                    if (unit.timer > 0)
                        unit.timer -= 0.1f;
                    if (unit.timer <= 0)
                    {
                        List<Tile> moveQueue = unit.GetMoveQueue();
                        Tile moveTo = moveQueue[0];

                        if (moveTo.GetFriendly() == false && moveTo.GetUnit() != null)
                        {
                            Unit enemy = moveTo.GetUnit();

                            Combat combat = new Combat(moveTo, ref unit, ref enemy);
                            combats.Add(combat);

                            //Clearly friendly move queue
                            moveQueue.Clear();
                            unit.SetMoveQueue(moveQueue);

                            //Clearing enemy move queue
                            moveQueue = enemy.GetMoveQueue();
                            moveQueue.Clear();
                            enemy.SetMoveQueue(moveQueue);
                        }
                        else
                        {
                            //Resetting units timer
                            unit.timer = 10f;

                            //Setting old tile to have no unit contained
                            Tile old = unit.GetTile();
                            map.GetTileMap()[old.Y, old.X].SetUnit(null);

                            //Setting new tile
                            unit.SetTile(moveTo);
                            unit.SetWorldPosition(moveTo.GetWorldPosition());
                            moveQueue.Remove(moveTo);
                            unit.SetMoveQueue(moveQueue);
                        }
                    }
                }

                //Updates tiles with units
                Tile tile = unit.GetTile();
                map.GetTileMap()[tile.Y, tile.X].SetUnit(unit);
                map.GetTileMap()[tile.Y, tile.X].SetFriendly(true);
            }

            //Updating enemy units
            foreach (Unit enemy in enemyUnits)
            {
                //Drawing enemy unit model onto the map
                Matrix4 trans = unitSize * Maths.CreateTranslationMatrix(new Vector3(0, 0, 0), enemy.GetWorldPosition()) * Matrix4.CreateTranslation(0, 0, 0.1f);
                enemy.GetModel().Draw(trans);

                //Drawing enemy organisation onto the map
                for (int i = 0; i < enemy.GetOrg(); i++)
                {
                    Vector3 offest = new Vector3(enemy.GetWorldPosition().X - (0.05f - ((float)i / 40)), enemy.GetWorldPosition().Y + 0.075f, 0);
                    Matrix4 orgTrans = Matrix4.CreateScale(0.01f) *
                        Maths.CreateTranslationMatrix(new Vector3(0, 0, 0), offest) *
                        Matrix4.CreateTranslation(0, 0, 0.1f);
                    org.Draw(orgTrans);
                }

                //Updating tiles
                Tile tile = enemy.GetTile();
                map.GetTileMap()[tile.Y, tile.X].SetUnit(enemy);
                map.GetTileMap()[tile.Y, tile.X].SetFriendly(false);
            }

            if (combats.Count > 0)
            {
                foreach (Combat combat in combats)
                {
                    Matrix4 trans = unitSize * Matrix4.CreateScale(0.5f) * Maths.CreateTranslationMatrix(new Vector3(0, 0, 0), combat.GetWorldPos()) * Matrix4.CreateTranslation(0, 0, 0.1f);
                    combatModel.Draw(trans);

                    //Ticking the combat over every 10 seconds
                    if (combat.timer > 0)
                        combat.timer -= 0.1f;
                    if (combat.timer <= 0)
                    {
                        //Getting the loser
                        ref Unit loser = ref combat.Roll();

                        //Deciding if the loser needs to retreat
                        bool retreat = false;
                        if (loser.GetOrg() == 0)
                            retreat = true;
                        else if (loser.GetOrg() - 1 == 0)
                        {
                            loser.SetOrg(loser.GetOrg() - 1);
                            retreat = true;
                        }
                        else
                            loser.SetOrg(loser.GetOrg() - 1);

                        //Retreating
                        if (retreat)
                        {
                            //Removing the combat from the list, as the combat is over
                            combats.Remove(combat);

                            //Finding a free tiloe to retreat to
                            foreach (var dir in Directions)
                            {
                                //Not only does the tile itself need to be free, but also the surrounding tiles
                                Tile possible = map.GetTileMap()[loser.GetTile().Y + dir.Y, loser.GetTile().X + dir.X];
                                if ((possible.GetUnit() == null) && possible.IsWalkable())
                                {
                                    bool free = false;
                                    foreach (var posDir in Directions)
                                    {
                                        Tile posCheck = map.GetTileMap()[possible.Y + posDir.Y, possible.X + posDir.X];
                                        if (posCheck.GetUnit() == null)
                                        {
                                            free = true;
                                            break;
                                        }
                                    }

                                    //If it's free then the unit retreats to there
                                    if (free)
                                    {
                                        Tile old = loser.GetTile();
                                        map.GetTileMap()[old.Y, old.X].SetUnit(null);
                                        loser.SetTile(possible);
                                        break;
                                    }
                                }
                            }

                            //If there are no more combats, the loop doesnt need to loop anymore
                            if (combats.Count() == 0)
                                break;
                            else
                                continue;
                        }  
                        //Resetting timer
                        combat.timer = 10f;
                    }
                }
            }

            foreach (TileDraw tileToDraw in tileDraw)
            {
                switch (tileToDraw.terrainIndex)
                {
                    case 0:
                        //plainsTileModel.Draw(tileToDraw.transformation);
                        break;
                    case 1:
                        plainsTileModel.Draw(tileToDraw.transformation);
                        break;
                    case 2:
                        cityTileModel.Draw(tileToDraw.transformation);
                        break;
                    case 3:
                        riverTileModel.Draw(tileToDraw.transformation);
                        break;
                    case 4:
                        seaTileModel.Draw(tileToDraw.transformation);
                        break;
                    case 5:
                        noEntryTileModel.Draw(tileToDraw.transformation);
                        break;
                    case 6:
                        forestTileModel.Draw(tileToDraw.transformation);
                        break;
                }
            }
        }

        public void CreateUnitMap()
        {
            //Makes sure the map isn't null before writing
            if (map != null)
                map.CreateMapFile();
            else
                ErrorList.Items.Add("Could not create Map File - No Map Found");
        }

        public bool ReadUnitMap()
        {
            bool successful = false;
            //Makes sure the map isn't null
            if (map != null)
            {
                map.ReadMapFile();
                foreach (Tile tile in map.GetTileMap())
                {
                    //Creates a unit for each tile with a unit
                    if (tile.GetUnitCode() == 1)
                    {
                        if (tile.GetFriendly())
                        {
                            Unit current = new Unit(tile, unitModel, map);
                            units.Add(current);
                        }
                        else
                        {
                            Unit current = new Unit(tile, enemyUnitModel, map);
                            enemyUnits.Add(current);
                        }
                    }
                }
                successful = true;
            }
            else
                ErrorList.Items.Add("Could not read Map File - No Map Found");
            return successful;
        }

        #region A*
        private List<Tile> AStar(Tile start, Tile goal)
        {
            Tile[,] tileMap = map.GetTileMap();

            //Creating open and close lists, open lists are nodes that can be searched
            //Closed lists are nodes that have been searched and therefore do not need to be searched
            PriorityQueue<Node, float> openList = new PriorityQueue<Node, float>();
            HashSet<Node> closeList = new HashSet<Node>();

            //The first node to be searched is the starting node
            Node startNode = new Node(ref start);
            startNode.G = 0;
            startNode.H = 0;
            openList.Enqueue(startNode, startNode.F);

            //While the current tile isn't the goal, since then there wouldn't need to be a search
            while (openList.Count > 0)
            {
                //Taking the lowest F cost node
                Node current = openList.Dequeue();

                //If tile with the lowest F is the goal then the search has ended
                if (current.Tile == goal)
                    return ReconstructPath(current);

                //Removing the current tile from the open list and into the close list, as it's search is going to be complete
                if (!closeList.Contains(current))
                    closeList.Add(current);

                //Searching all the neighbours of the node
                foreach (var direction in Directions)
                {
                    int neighbourX = current.Tile.X + direction.X;
                    int neighbourY = current.Tile.Y + direction.Y;

                    //If the direciton is an invalid direction, the loop skips to the next direction
                    try
                    {
                        Tile test = tileMap[neighbourY, neighbourX];
                    }
                    catch (Exception)
                    {
                        continue;
                    }

                    Node neighbour = new Node(ref tileMap[neighbourY, neighbourX]);

                    //If the tile is not walkable or the close list constains the tile, the loop skips
                    if (!neighbour.Tile.IsWalkable())
                        continue;
                    if (closeList.Contains(neighbour))
                        continue;

                    float distCost = current.G + GetDistance(current.Tile, neighbour.Tile);
                    float heuristicCost = Heuristics(neighbour.Tile, goal);
                    float fCost = distCost + heuristicCost;

                    if (fCost < neighbour.F)
                    {
                        neighbour.Parent = current;
                        neighbour.G = distCost;
                        neighbour.H = heuristicCost;

                        openList.Enqueue(neighbour, neighbour.F);
                    }
                }
            }

            return null;
        }

        //Diagonal distance ideal for 8 possible directions of movement on a 2D grid
        private float Heuristics(Tile node, Tile goal)
        {
            //Costs for moving
            float costNonDiag = 1.0f;
            float costDiag = 1.4f; //Approximation of sqrt 2

            //Manhattan distance
            float manX = Math.Abs(node.X - goal.X);
            float manY = Math.Abs(node.Y - goal.Y);

            //Calulates the number of steps if the diagonal can't be taken
            //Then subtracts the number of steps saved by taking the diagonal
            //There are Math.Min(max, manY) diagonal steps, and each costs costDiag but saves 2 costNonDiag
            //Small multiplier to prevent ties
            return (costNonDiag * (manX + manY) + (costDiag - 2 * costNonDiag) * Math.Min(manX, manY)) * (1 + 0.001f);
        }

        private float GetDistance(Tile node, Tile goal)
        {
            //Costs for moving
            float costNonDiag = 1.0f;
            float costDiag = 1.4f; //Approximation of sqrt 2

            //Manhattan distance
            float dX = Math.Abs(node.X - goal.X);
            float dY = Math.Abs(node.Y - goal.Y);

            if (dX == 1 && dY == 1)
                return costDiag;
            else
                return costNonDiag;
        }

        private List<Tile> ReconstructPath(Node current)
        {
            List<Tile> tiles = new List<Tile>();
            while (current != null)
            {
                tiles.Add(current.Tile);
                current = current.Parent;
            }
            tiles.Reverse();
            tiles.Remove(tiles.First());
            return tiles;
        }

        //Structure for containing A* relevant information on Tiles
        internal class Node
        {
            //Doesn't need to be written to
            public readonly Tile Tile;

            public Node Parent { get; set; }
            public float H { get; set; }
            public float G { get; set; }
            public float F => G + H;
            public Node(ref Tile tile)
            {
                //Copying the pointer into the object, no need to copy the whole tile into here
                Tile = tile;
                G = float.MaxValue;
                H = float.MaxValue;
            }
        }

        //Contains all the possible directions of movement
        private static readonly (int X, int Y)[] Directions =
        {
            (0, 1), //Right
            (1, 0), //Below
            (0, -1), //Left
            (-1, 0), //Above
            (1, 1), //Bottom Right
            (-1, 1), //Top Right
            (1, -1), //Bottom Left
            (-1, -1) //Top Left
        };
        #endregion

        #region Mouse Conversion Maths
        private Vector3 ScreenToWorld(Vector3 screenPos)
        {
            Vector2 screenSize = new Vector2(OpenGLControl.ClientSize.Width, OpenGLControl.ClientSize.Height);

            // Getting the depth value of the pixel at the mouse position, this is between 0 and 1
            float winZ;
            float[] depthValue = new float[1];
            GL.ReadPixels((int)screenPos.X, (int)screenPos.Y, 1, 1, PixelFormat.DepthComponent, PixelType.Float, depthValue);
            winZ = depthValue[0];

            // Convert the screen space coordinates to clip space coordinates
            Vector4 result = new Vector4(
                (2.0f * screenPos.X) / screenSize.X - 1.0f,         // Convert X to range [-1, 1]
                -((2.0f * screenPos.Y) / screenSize.Y - 1.0f),      // Convert Y to range [-1, 1], flipping Y axis
                2.0f * winZ - 1.0f,                                 // Convert Z to range [-1, 1]
                1.0f                                                // W component, used for perspective division
            );

            // Calculate the inverse of the view projection matrix
            Matrix4 viewProj = Camera.GetViewMatrix() * Camera.GetProjectionMatrix();
            Matrix4 invViewProj = Matrix4.Invert(viewProj);

            // Transform the clip space coordinates to world space
            Vector4 worldSpace = result * invViewProj;

            // Divide by the W component to get the final world space position
            worldSpace.W = 1.0f / worldSpace.W;
            worldSpace.X *= worldSpace.W;
            worldSpace.Y *= worldSpace.W;
            worldSpace.Z *= worldSpace.W;

            Vector3 final = new Vector3(worldSpace.X, worldSpace.Y, worldSpace.Z);

            return final;
        }

        private Tile ClosestTileToMouse(Vector3 mouseWorld)
        {
            //Setting the initial minimum distance to a value higher than the distance would ever be
            float minDistance = float.MaxValue;
            Tile closestTile = null;

            foreach (Tile tile in map.GetTileMap())
            {
                //Getting the distance between the mouse click and the tile
                float distance = MathF.Sqrt(MathF.Pow(tile.GetWorldPosition().X - mouseWorld.X, 2) +
                                            MathF.Pow(tile.GetWorldPosition().Y - mouseWorld.Y, 2));
                //If the distance is less than the minimum distance
                if (distance < minDistance)
                {
                    //Set the minimum distance to the distance
                    minDistance = distance;
                    //Set the closest tile to the current tile
                    closestTile = tile;
                }
            }

            return closestTile;
        }
        #endregion

        #region Events
        private void OnClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                //Retrieving the closest unit to the mouse and setting that as a selected unit

                Vector3 mouseWorld = ScreenToWorld(new Vector3(e.X, e.Y, 0));

                Tile clickeddTile = ClosestTileToMouse(mouseWorld);
                foreach (Unit unit in units)
                {
                    if (unit.GetTile() == clickeddTile)
                    {
                        selectedUnit = unit;
                        unitSelected = true;
                    }
                }
            }

            if (e.Button == MouseButtons.Right && unitSelected)
            {
                //If a unit is selected, then it is able to be moved
                unitSelected = false;

                Vector3 mouseWorld = ScreenToWorld(new Vector3(e.X, e.Y, 0));
                Tile goal = ClosestTileToMouse(mouseWorld);
                Tile current = selectedUnit.GetTile();

                selectedUnit.SetMoveQueue(AStar(current, goal));
                selectedUnit.timer = 10;

                //Setting it as null so that the game doesn't get confused doing anything else
                selectedUnit = null;
            }
        }

        private void MouseDown(object sender, MouseEventArgs e)
        {
            //If the button held down is right clicked, right click is set to true
            //And the last position the mouse clicked is retrieved
            if (e.Button == MouseButtons.Middle)
            {
                mouseDrag = true;
                lastDrag = MouseToClip();
            }
        }

        private void MouseUp(object sender, MouseEventArgs e)
        {
            //If the button released is right click, right click is set to false
            if (e.Button == MouseButtons.Middle)
                mouseDrag = false;
        }

        private void OnScroll(object sender, MouseEventArgs e)
        {
            //Camera zooming
            Camera.FOV -= (e.Delta / 120) * 1.25f;
        }
        #endregion

        #region MouseDragging
        private Vector3 MouseToClip()
        {
            //Converting screen coordinates into OpenGL clip space coordinates
            var medium = formControl.PointToClient(Control.MousePosition);
            Vector3 result = new Vector3();
            result.X = -2 * medium.X / (float)base.OpenGLControl.ClientSize.Width - 1;
            result.Y = 2 * medium.Y / (float)base.OpenGLControl.ClientSize.Height - 1;
            result.Z = 0;
            return result;
        }
        private void MouseDragging()
        {
            //Getting current mouse position
            var mouseVec = MouseToClip();

            //Vector from last position (A) to current mouse click (B)
            //A --> B = b-a
            var delta = mouseVec - lastDrag;
            
            //Adding this position to the camera positon to move the camera
            Camera.Position += delta;

            //The new last place the mouse clicked is where the mouse currently clicked
            lastDrag = MouseToClip();
        }
        #endregion

        struct ModelDraw
        {
            public Model model;
            public Matrix4 transformation;
        }
    }
}
