using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OpenTK.Mathematics;
using Assimp.Configs;
using OpenTK.Graphics.OpenGL;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace GLControl
{
    internal class Mesh
    {
        //public List<float> vertices = new List<float>();
        public float[] vertices;
        public uint[] indicies;
        public Texture[] textures;

        private int VAO, VBO, EBO;

        private Shader shader;
        private Camera camera;
        public Mesh(float[] vertices, uint[] indicies) //, Texture[] textures)
        {
            this.vertices = vertices;
            this.indicies = indicies;
            //this.textures = textures;

            shader = Form1.LightingShader;
            camera = Form1.Camera;

            SetupMesh();
        }

        private void SetupMesh()
        {
            //Binding vertex and element buffer objects
            //REMEMBER TO USE LEARNOPENTK TO EXPLAIN HOW IT WORKS 
            VBO = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VBO);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Count() * sizeof(float), vertices, BufferUsageHint.StaticDraw);
            
            EBO = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, EBO);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indicies.Length * sizeof(uint), indicies, BufferUsageHint.StaticDraw);

            VAO = GL.GenVertexArray();
            GL.BindVertexArray(VAO);
            int vertexLocation = shader.GetAttribLocation("aPos");
            GL.EnableVertexAttribArray(vertexLocation);
            GL.VertexAttribPointer(vertexLocation, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            int normalLocation = shader.GetAttribLocation("aNormal");
            GL.EnableVertexAttribArray(normalLocation);
            GL.VertexAttribPointer(normalLocation, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 3 * sizeof(float));
        }

        public void Draw(Matrix4 transformation)
        {
            GL.BindVertexArray(VAO);

            var transform = Matrix4.Identity * transformation;

            shader.SetMatrix4("transform", transform);
            shader.SetMatrix4("projection", camera.GetProjectionMatrix());
            shader.SetMatrix4("view", camera.GetViewMatrix());

            Vector3 lightPos = new Vector3(1.2f, 1.0f, 2.0f);

            shader.SetVector3("objectColor", new Vector3(1.0f, 0.5f, 0.31f));
            shader.SetVector3("lightColor", new Vector3(1.0f, 1.0f, 1.0f));
            shader.SetVector3("lightPos", lightPos);
            shader.SetVector3("viewPos", camera.Position);

            GL.DrawElements(BeginMode.Triangles, indicies.Length, DrawElementsType.UnsignedInt, 0);
        }
    }

    /*
    struct Vertex
    {
        Vector3 Position;
        Vector3 Normal;
        Vector2 TextureCoords;
    }
    */

    struct Texture
    {
        uint id;
        string type;
    }
}
