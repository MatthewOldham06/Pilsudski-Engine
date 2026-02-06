using OpenTK.Mathematics;
using StbImageSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

using Vector2 = OpenTK.Mathematics.Vector2;
using Vector3 = OpenTK.Mathematics.Vector3;

namespace GLControl
{
    internal class Map
    {
        private Tile[,] TileMap;
        private string UnitMapName;
        public Map(string path, Model model)
        {
            CreateTiles(path, model);
            UnitMapName = path;
        }

        #region Map loading methods
        private void CreateTiles(string path, Model model)
        {
            //Retreiving raw byte data of the image from file
            StbImage.stbi_set_flip_vertically_on_load(0);
            ImageResult tileImage = ImageResult.FromStream(File.OpenRead(path), ColorComponents.RedGreenBlueAlpha);
            byte[] tileByteData = tileImage.Data;

            //Creating a new 2D array of pixels that can efficiently store the image as a concievable "map" of pixelss
            Pixel[,] tilePixelMap = new Pixel[tileImage.Height, tileImage.Width];

            //Retrieving byte data and putting into pixel structs and pixel data array
            int j = 0, k = 0;
            for (int i = 0; i < tileByteData.Length; i+=4)
            {
                //Putting paramaters into pixel object, i = R, i + 1 = G, i + 2 = B, 
                //i is stepped by 4 as the i + 4 is the Alpha value, which is not needed
                Pixel pixel = new Pixel(tileByteData[i], tileByteData[i + 1], tileByteData[i + 2]);
                tilePixelMap[j, k] = pixel;

                //If the index along the x axis is greater than the width of the image
                if (k + 1 >= tileImage.Width)
                {
                    //Move to the row below, provided that row is not below the height of the image
                    if (j + 1 < tileImage.Height)
                        j += 1;
                    k = 0;
                }
                else
                    k += 1;
            }

            //Arranging pixels into list of tiles, that contain all pixels within the tile
            int tileHeight = 25, tileWidth = 25, stepY = 0, stepX = 0;
            Tile[,] tileMap = new Tile[tileImage.Height / tileHeight, tileImage.Width / tileWidth];

            //Looping through tileMap x-axis
            for (int tileMapWidth = 0; tileMapWidth < tileMap.GetLength(1); tileMapWidth++) 
            {
                //Looping through tileMap y-axis
                for (int tileMapHeight = 0; tileMapHeight < tileMap.GetLength(0); tileMapHeight++) 
                {
                    List<Pixel> tilePixels = new List<Pixel>();
                    Vector3 modelPos = new Vector3();

                    int middleY = (stepY + (tileHeight / 2)) - 1;
                    int middleX = (stepX + (tileWidth / 2)) - 1;
                    //Looping through tilePixelMap y-axis for pixels contained within tile
                    for (int pixelMapHeight = stepY; pixelMapHeight < tileHeight + stepY; pixelMapHeight++)
                    {
                        //Looping through tilePixelMap x-axis for pixels contained within the tile
                        for (int pixelMapWidth = stepX; pixelMapWidth < tileWidth + stepX; pixelMapWidth++)
                        {
                            //Finding the middle pixel, as calculating world space co ordinates for each pixel would be very resource intensive
                            //And not worth it
                            if (pixelMapHeight == middleY && pixelMapWidth  == middleX)
                            {
                                //Calculating pixel UV co-ordinates
                                float u = (float)pixelMapWidth / (float)tileImage.Width;
                                float v = 1 - ((float)pixelMapHeight / (float)tileImage.Height);
                                Vector2 pixelUV = new Vector2(u, v);

                                modelPos = UVtoModel(pixelUV, model);
                            }

                            tilePixels.Add(tilePixelMap[pixelMapHeight, pixelMapWidth]);
                        }
                    }

                    //Determining terrain index of tile
                    int terrainIndex;

                    if (tileMapWidth == 0 || tileMapHeight == 0 || tileMapWidth == tileMap.GetLength(1) - 1 || tileMapHeight == tileMap.GetLength(0) - 1)
                        terrainIndex = 5;
                    else
                        terrainIndex = DetermineTerrain(tilePixels);

                    //Creating tile
                    Tile currentTile = new Tile(terrainIndex, modelPos, tileMapWidth, tileMapHeight);

                    //Adding tile to the tile list
                    tileMap[tileMapHeight, tileMapWidth] = currentTile;

                    //Changing the area of pixels that's next going to be put into a tile
                    if (stepY + tileHeight >= tilePixelMap.GetLength(0))
                    {
                        stepY = 0;

                        if (stepX + tileWidth <= tilePixelMap.GetLength(1))
                            stepX += tileWidth;
                    }
                    else
                        stepY += tileHeight;
                }
            }

            this.TileMap = tileMap;
        }

        private int DetermineTerrain(List<Pixel> tilePixels)
        {
            //Creating counter structures
            CountingPixel plainsCount = new CountingPixel(), cityCount = new CountingPixel(), riverCount = new CountingPixel(),
                seaCount = new CountingPixel(), noEntryCount = new CountingPixel(), notDefinedCount = new CountingPixel(), forestCount = new CountingPixel();

            notDefinedCount.terrainIndex = 0;
            plainsCount.terrainIndex = 1;
            cityCount.terrainIndex = 2;
            riverCount.terrainIndex = 3;
            seaCount.terrainIndex = 4;
            noEntryCount.terrainIndex = 5;
            forestCount.terrainIndex = 6;

            //Checking terrain value of each pixel in tile
            foreach (Pixel pixel in tilePixels)
            {
                switch (pixel.DetermineTerrain())
                {
                    //Counting amount of pre-defined colour pixels in tile
                    case 0: notDefinedCount.counter += 1; break;
                    case 1: plainsCount.counter += 1; break;
                    case 2: cityCount.counter += 1; break;
                    case 3: riverCount.counter += 1; break;
                    case 4: seaCount.counter += 1; break;
                    case 5: noEntryCount.counter += 1; break;
                    case 6: forestCount.counter += 1; break;
                }
            }

            //Bubble sort to determine majority terrain of tile
            CountingPixel[] tileCounts =
                { plainsCount, cityCount, riverCount, seaCount,
                        noEntryCount, notDefinedCount, forestCount };

            bool sorted = false, swapped = false;
            while (!sorted)
            {
                swapped = false;
                for (int i = 0; i < tileCounts.Length; i++)
                {
                    if (i < tileCounts.Length - 1 && tileCounts[i].counter > tileCounts[i + 1].counter)
                    {
                        CountingPixel temp = tileCounts[i + 1];
                        tileCounts[i + 1] = tileCounts[i];
                        tileCounts[i] = temp;
                        swapped = true;
                    }
                }
                if (swapped == false)
                    sorted = true;
            }

            return tileCounts[tileCounts.Length - 1].terrainIndex;
        }

        private Vector3 UVtoModel(Vector2 pixelUV, Model model)
        {
            Vector3 tilePos = new Vector3();

            bool triFound = false;
            for (int i = 0; i < model.vertices.Length; i += 24)
            {
                //Setting the vectors to the texture co-ords (UV co-ords) of the 3 vertices of each triangle
                //Each 8 items in the array is the data for a triangle (012 verts, 345 norms, 67 tex), last 2 in the 8 grouping being tex co ords
                Vector2 uv0 = new Vector2(model.vertices[i + 6], model.vertices[i + 7]);
                Vector2 uv1 = new Vector2(model.vertices[i + 14], model.vertices[i + 15]);
                Vector2 uv2 = new Vector2(model.vertices[i + 22], model.vertices[i + 23]);

                //Calculating Barycentric co-ordinates
                Vector3 baryCoord = CalculateBarycentric(pixelUV, uv0, uv1, uv2);

                //Using these to see if the pixel lies within this triangle
                if (baryCoord.X >= 0 && baryCoord.X <= 1 && //Alpha is between 1 and 0
                    baryCoord.Y >= 0 && baryCoord.Y <= 1 && //Beta is betwene 1 and 0
                    baryCoord.Z >= 0 && baryCoord.Z <= 1 &&
                    Math.Abs(baryCoord.X + baryCoord.Y + baryCoord.Z) - 1 < 0.001f) //Gamma is between 1 and 0
                {
                    //If this is true the pixel lies within the triangle and interpolation can be carried out
                    Vector3 tri0 = new Vector3(model.vertices[i], model.vertices[i + 1], model.vertices[i + 2]);
                    Vector3 tri1 = new Vector3(model.vertices[i + 8], model.vertices[i + 9], model.vertices[i + 10]);
                    Vector3 tri2 = new Vector3(model.vertices[i + 16], model.vertices[i + 17], model.vertices[i + 18]);

                    tilePos = (baryCoord.X * tri0) + (baryCoord.Y * tri1) + (baryCoord.Z * tri2);
                    triFound = true;
                }

                if (triFound)
                    break;
            }

            return tilePos;
        }

        private Vector3 CalculateBarycentric(Vector2 pixelUV, Vector2 uv0, Vector2 uv1, Vector2 uv2)
        {
            //Vector from the edge of vertex 0 to vertex1
            Vector2 vector0 = uv1 - uv0;
            //Edge of vertex 0 to vertex 2
            Vector2 vector1 = uv2 - uv0;
            //Edge of vertex 0 to the pixel
            Vector2 vector2 = pixelUV - uv0;

            //Dot product between vector 0 and itself (square length of the edge between v0 and v1)
            float dot00 = Maths.Dot(vector0, vector0);
            //Dot of vector 0 and vector 1 (showing how much v0 and v1 are aligned)
            float dot01 = Maths.Dot(vector0, vector1);
            //Dot of vector 1 with itself (square length of edge between v0 and v2)
            float dot11 = Maths.Dot(vector1, vector1);
            //Dot of vector 2 and vector 0 (how much of the pixel lies along the edge between v0 and v1)
            float dot20 = Maths.Dot(vector2, vector0);
            //Dot of vector 2 and vector 1 (how much of the pixel lies along the edge of v0 to v2)
            float dot21 = Maths.Dot(vector2, vector1);

            //Normalises the barycentric coordinates and keeps them as a proportion of the calculated triangle
            //Meaning the weights can be accurately calculated
            float denominator = (dot00 * dot11) - (dot01 * dot01);

            //Barycentric weight of uv0
            float beta = ((dot11 * dot20) - (dot01 * dot21)) / denominator;
            //Barycentric weight of uv1
            float gamma = ((dot00 * dot21) - (dot01 * dot20)) / denominator;
            //Barycentric weight of uv2
            float alpha = 1 - beta - gamma;

            return new Vector3(alpha, beta, gamma);
        }
        #endregion

        #region Affiliated classes
        internal class Pixel
        {
            private byte R, G, B;
            public Pixel(byte R, byte G, byte B)
            {
                this.R = R;
                this.G = G;
                this.B = B;
            }

            private byte GetR() { return R; }
            private byte GetG() { return G; }
            private byte GetB() { return B; }

            private void SetR(byte R) { this.R = R; }
            private void SetG(byte G) { this.G = G; } 
            private void SetB(byte B) { this.B = B; }

            public int DetermineTerrain()
            {
                int terrainCode = 0; //Undefined
                if (R == 0 && G == 255 && B == 0)
                    terrainCode = 1; //Plains
                else if (R == 125 && G == 125 && B == 125)
                    terrainCode = 2; //City
                else if (R == 144 && G == 213 && B == 255)
                    terrainCode = 3; //River
                else if (R == 0 && G == 0 && B == 255)
                    terrainCode = 4; //Sea
                else if (R == 255 && G == 0 && B == 0)
                    terrainCode = 5; //No Entry
                else if (R == 0 && G == 125 && B == 0)
                    terrainCode = 6; //Forest
                return terrainCode;
            }
        }

        internal class Tile
        {
            public readonly int TerrainIndex;
            public readonly int X, Y;

            private int unitCode;
            private bool friendly;

            private Vector3 worldPos;
            private Vector3 modelPos;

            private Unit unit;

            public Tile(int terrainIndex, Vector3 modelPos, int X, int Y)
            {
                TerrainIndex = terrainIndex;
                this.X = X; this.Y = Y;

                worldPos = modelPos;
                this.modelPos = modelPos;

                unitCode = 0;
                friendly = true;
                unit = null;
            }

            public void UpdateWorldPos(Matrix4 transformation)
            {
                worldPos = Vector3.TransformVector(modelPos, transformation);
            }

            public void SetUnitCode(int unitCode) { this.unitCode = unitCode; }
            public void SetFriendly(bool friendly) { this.friendly = friendly; }
            public void SetUnit(Unit unit) { this.unit = unit; }

            public Unit GetUnit() { return unit; }
            public bool GetFriendly() { return this.friendly; }
            public int GetUnitCode() { return unitCode; }
            public Vector3 GetWorldPosition() { return worldPos; }
            public Vector3 GetModelPosition() { return modelPos; }


            public bool IsWalkable()
            {
                if (TerrainIndex == 0 || TerrainIndex == 4 || TerrainIndex == 5)
                    return false;
                else
                    return true;
            }
        }

        struct CountingPixel
        {
            public int terrainIndex;
            public int counter;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Updates the position of each tile within the map.
        /// </summary>
        /// <param name="transformation"></param>
        public void UpdateTiles(Matrix4 transformation)
        {
            foreach (Tile tile in TileMap)
            {
                tile.UpdateWorldPos(transformation);
            }
        }

        public void CreateMapFile()
        {
            //Making sure the path copys to the project files
            string projectDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            string filePath = Path.Combine(projectDirectory, "Map Files", "UnitMap.csv");

            //Creating the file
            StreamWriter writer = new StreamWriter(filePath);
            for (int tileY = 0; tileY < TileMap.GetLength(0); tileY++) 
            {
                for (int tileX = 0; tileX < TileMap.GetLength(1); tileX++)
                {
                    //Different character in the cell depending on tile type
                    string inputChar;
                    switch (TileMap[tileY, tileX].TerrainIndex)
                    {
                        case 1:
                            inputChar = "-"; //Plains
                            break;
                        case 2:
                            inputChar = "[]"; //City
                            break;
                        case 3:
                            inputChar = "_"; //River
                            break;
                        case 4:
                            inputChar = "~~~"; //Sea
                            break;
                        case 5:
                            inputChar = "X"; //No Entry
                            break;
                        case 6:
                            inputChar = "^^^"; //Forest
                            break;
                        default:
                            inputChar = "?"; //Anything else
                            break;
                    }
                    writer.Write(inputChar + ",");
                }
                writer.WriteLine();
            }

            //Closes the file to end it
            writer.Close();
        }

        public void ReadMapFile()
        {
            //Takes in the map file
            string projectDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            string filePath = Path.Combine(projectDirectory, "Map Files", "UnitMap.csv");

            StreamReader reader = new StreamReader(filePath);

            //Reads each line
            string line;
            int y = 0;
            while ((line = reader.ReadLine()) != null)
            {
                //Splits the cells as tiles
                int x = 0;
                string[] data = line.Split(',');
                foreach (string value in data)
                {
                    //Sees if theres a unit within
                    if (value.Contains('1'))
                        TileMap[y, x].SetUnitCode(1);

                    //And if the unit is friendly or not
                    if (value.Contains('*'))
                        TileMap[y, x].SetFriendly(false);
                    x += 1;
                }
                y += 1;
            }

            //Closes file upon completion
            reader.Close();
        }

        public Tile[,] GetTileMap() { return TileMap; }
        #endregion
    }
}
