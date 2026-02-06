using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OpenTK.Mathematics;
using Assimp.Configs;
using Assimp;
using Assimp.Unmanaged;
using static OpenTK.Graphics.OpenGL.GL;
using System.Drawing.Design;

namespace GLControl
{
    internal class Model
    {
        //Private list of meshes is needed to store all meshes in the scene
        private List<Mesh> meshes;

        //Public vertex array for the model so that the world co-ordinates of tiles can be determined
        public float[] vertices;
        public Model(string path)
        {
            //All the model data is stored in a single text file, which needs to be interpereted and returned
            string diffuseMapPath, modelPath, specMapPath, shininessInput;
            RetrievePaths(path, out modelPath, out diffuseMapPath, out specMapPath, out shininessInput);

            modelPath = "Models/" + modelPath;
            diffuseMapPath = "Textures/" + diffuseMapPath;
            specMapPath = "Textures/" + specMapPath;
            int shininess = Convert.ToInt16(shininessInput);

            Texture diffuseMap = new Texture(diffuseMapPath);
            Texture specMap = new Texture(specMapPath);

            meshes = new List<Mesh>();

            //Creating the assimp importer object and loading the model file as defined by the user
            //Into assimp, resulting a scene

            AssimpContext importer = new AssimpContext();
            var scene = importer.ImportFile(modelPath);

            foreach (Assimp.Mesh mesh in scene.Meshes)
            {
                //Retrieving mesh data and passing it to the mesh class
                float[] vertices = GetMeshVertices(mesh);
                this.vertices = vertices;
                uint[] indices = GetMeshIndices(mesh);
                //Assimp.Material currentMaterial = scene.Materials[mesh.MaterialIndex];
                //Material material = GetMaterial(currentMaterial);
                Material material = new Material();
                material.diffuseMap = diffuseMap;
                material.specMap = specMap;
                material.shininess = shininess;
                
                //Once all the mesh data is retrieved from assimp a new mesh object is created
                Mesh currentMesh = new Mesh(vertices, indices, material);
                meshes.Add(currentMesh); //And added to the list
            }
        }

        private void RetrievePaths(string path, out string modelPath, out string diffuseMapPath, out string specMapPath, out string shininess)
        {
            //Reading the .txt file
            StreamReader file = null;
            bool successful = true;
            try
            {
                file = new StreamReader(path);
            }
            catch (Exception exception)
            {
                Engine.ErrorList.Items.Add($"Error in reading model text file, Exception {exception}");
                successful = false;
            }

            if (successful)
            {
                //Reading model path
                string line;
                try
                {
                    line = file.ReadLine();
                    string mPath = line.Split(':')[1];
                    modelPath = mPath;
                }
                catch (Exception exception)
                {
                    Engine.ErrorList.Items.Add($"Error in reading model path, Exception {exception}");
                    throw;
                }

                //Reading diffuse path
                try
                {
                    line = file.ReadLine();
                    string dPath = line.Split(':')[1];
                    diffuseMapPath = dPath;
                }
                catch (Exception exception)
                {
                    Engine.ErrorList.Items.Add($"Error in reading diffuse path, Exception {exception}");
                    throw;
                }


                //Reading specular path
                try
                {
                    line = file.ReadLine();
                    string sPath = line.Split(':')[1];
                    specMapPath = sPath;
                }
                catch (Exception exception)
                {
                    Engine.ErrorList.Items.Add($"Error in reading specular path, Exception {exception}");
                    throw;
                }

                //Reading shininess
                try
                {
                    line = file.ReadLine();
                    string shine = line.Split(':')[1];
                    int shineTest = Convert.ToInt32(shine);

                    //Checks the shininess is a power of 2, which is a requirement by the renderer
                    //To be a power of 2 it must be greater or equal to 2, bitwise AND checks if it is a power
                    if (shineTest >= 2 && (shineTest & (shineTest - 1)) == 0)
                        shininess = shine;
                    else
                        shininess = "2";
                }
                catch (Exception exception)
                {
                    Engine.ErrorList.Items.Add($"Error in reading shininess, Exception {exception}");
                    throw;
                }

                file.Close();
            }
            else
            {
                modelPath = "plane.dae";
                diffuseMapPath = "error";
                specMapPath = "error";
                shininess = "8";
            }
        }

        public void Draw(Matrix4 transformation)
        {
            foreach (Mesh mesh in meshes)
            {
                mesh.Draw(transformation);
            }
        }

        private float[] GetMeshVertices(Assimp.Mesh mesh)
        {
            //Checking how big the return array needs to be
            //Based on existence of normals / tex coords
            int arrayMult = 6;
            if (mesh.HasTextureCoords(0))
                arrayMult += 2;

            //Defining the return array
            float[] returnArray = new float[mesh.Vertices.Count * arrayMult];
            //Getting the texCoord array
            List<Vector3D>[] texCoords = new List<Vector3D>[mesh.TextureCoordinateChannelCount];
            texCoords = mesh.TextureCoordinateChannels;
            int stride = 0;
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                //Adding the fragment positions
                returnArray[stride] = mesh.Vertices[i].X;
                stride++;
                returnArray[stride] = mesh.Vertices[i].Y;
                stride++;
                returnArray[stride] = mesh.Vertices[i].Z;
                stride++;

                //Adding fragment normals
                returnArray[stride] = mesh.Normals[i].X;
                stride++;
                returnArray[stride] = mesh.Normals[i].Y;
                stride++;
                returnArray[stride] = mesh.Normals[i].Z;
                stride++;

                //Manually calculate normals


                //Vector3 previousVector = new Vector3();
                //if (i - 1 < 0)
                //    previousVector = Vec3Dto3(mesh.Vertices[mesh.Vertices.Count - 1]);
                //else
                //    previousVector = Vec3Dto3(mesh.Vertices[i - 1]);
                ////Vector3D previousVector = mesh.Vertices[i - 1];

                //Vector3 currentVector = Vec3Dto3(mesh.Vertices[i]);

                //Vector3 postVector = new Vector3();
                //if (i + 1 > mesh.Vertices.Count - 1)
                //    postVector = Vec3Dto3(mesh.Vertices[0]);
                //else
                //    postVector = Vec3Dto3(mesh.Vertices[i + 1]);

                //Vector3 normal = new Vector3(); 


                ////"Newells" method
                ////Vector3 normal = new Vector3(0, 0, 0);

                //Vector3[] normals = CalcNormals(mesh.Vertices, GetMeshIndices(mesh));
                //Vector3 normal = normals[i];
                ////Add them to return array
                //returnArray[stride] = normal.X;
                //stride++;
                //returnArray[stride] = normal.Y;
                //stride++;
                //returnArray[stride] = normal.Z;
                //stride++;

                //Adding tex coords, shader and mesh loading process is only set up for
                //one coord channel, so only texCoords[0] is used
                returnArray[stride] = texCoords[0][i].X;
                stride++;
                returnArray[stride] = texCoords[0][i].Y;
                stride++;
                //if (mesh.HasTextureCoords(0))
                //{
                //}
            }
            
            return returnArray;
        }

        private Vector3[] CalcNormals(List<Vector3D> vertices, uint[] indices)
        {
            Vector3[] normals = new Vector3[vertices.Count];

            for (int i = 0; i < indices.Count(); i+=3)
            {
                Vector3 v1 = Vec3Dto3(vertices[(int)indices[i]]);
                Vector3 v2 = Vec3Dto3(vertices[(int)indices[i + 1]]);
                Vector3 v3 = Vec3Dto3(vertices[(int)indices[i + 2]]);

                Vector3 triangleCross = Maths.Cross(v2 - v1, v3 - v1);

                normals[(int)indices[i]] += triangleCross;
                normals[(int)indices[i + 1]] += triangleCross;
                normals[(int)indices[i + 1]] += triangleCross;
            }
            foreach (Vector3 normal in normals)
            {
                Maths.Normalise(normal);
            }
            return normals;
        }

        private uint[] GetMeshIndices(Assimp.Mesh mesh)
        {
            List<uint> returnList = new List<uint>();

            for (int i = 0; i < mesh.FaceCount; i++)
            {
                //Looping through each face and retrieving the indices
                Face face = mesh.Faces[i];
                for (int j = 0; j < face.IndexCount; j++)
                {
                    returnList.Add(Convert.ToUInt32(face.Indices[j]));
                }
            }

            return returnList.ToArray();
        }

        private Material GetMaterial(Assimp.Material currentMaterial)
        {
            Material material = new Material();

            //if (currentMaterial.HasColorAmbient)
            //    material.ColourAmbient = ColourToVec3(currentMaterial.ColorAmbient);
            //if (currentMaterial.HasColorDiffuse)
            //    material.ColourDiffuse = ColourToVec3(currentMaterial.ColorDiffuse);
            //if (currentMaterial.HasColorSpecular)
            //    material.ColourSpecular = ColourToVec3(currentMaterial.ColorSpecular);

            return material;
        }

        private Vector3 ColourToVec3(Color4D colour)
        {
            Vector3 colourVec = new Vector3();
            colourVec.X = colour.R;
            colourVec.Y = colour.G;
            colourVec.Z = colour.B;
            return colourVec;
        }

        private Vector3 Vec3Dto3(Vector3D input)
        {
            return new Vector3(input.X, input.Y, input.Z);
        }

        private Vector3D Vec3to3D(Vector3 input)
        {
            return new Vector3D(input.X, input.Y, input.Z);
        }
    }
}
