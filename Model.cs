using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assimp;
using Assimp.Configs;
using OpenTK.Mathematics;

namespace GLControl
{
    internal class Model
    {
        List<Mesh> meshes = new List<Mesh>();
        public Model(string path)
        {
            LoadModel(path);
        }

        private void LoadModel(string path)
        {
            AssimpContext importer = new AssimpContext();
            var scene = importer.ImportFile(path);
            ProcessNode(scene, scene.RootNode);
        }

        public void Draw(Matrix4 transformation)
        {
            foreach (Mesh mesh in meshes) 
            {
                mesh.Draw(transformation);
            }
        }

        private void ProcessNode(Scene scene, Node node)
        {
            foreach(Assimp.Mesh mesh in scene.Meshes)
            {
                float[] vertices = GetMeshVerts(mesh);
                Mesh currentMesh = new Mesh(vertices, mesh.GetUnsignedIndices());
                meshes.Add(currentMesh);
            }
        }

        private float[] GetMeshVerts(Assimp.Mesh mesh)
        {
            List<float> medium = new List<float>();
            for (int i = 0; i < mesh.Normals.Count() + mesh.Vertices.Count(); i++)
            {
                medium.Add(mesh.Vertices[i].X);
                medium.Add(mesh.Vertices[i].Y);
                medium.Add(mesh.Vertices[i].Z);

                medium.Add(mesh.Normals[i].X);
                medium.Add(mesh.Normals[i].Y);
                medium.Add(mesh.Normals[i].Z);
            }
            float[] result = new float[medium.Count];
            for (int i = 0; i < medium.Count; i++)
            {
                result[i] = medium[i];
            }
            return result;
        }

        private uint[] GetMeshIndicies(Assimp.Mesh mesh)
        {
            List<uint> medium = new List<uint>();
            for (int i = 0; i < mesh.FaceCount; i++)
            {
                foreach (Face face in mesh.Faces)
                {
                }
            }

            uint[] result = new uint[medium.Count];
            for (int i = 0; i < medium.Count; i++)
            {
                result[i] = medium[i];
            }
            return result;
        }
    }
}
