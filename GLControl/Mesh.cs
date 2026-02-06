using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using System.ComponentModel.DataAnnotations;

namespace GLControl
{
    internal class Mesh
    {
        //Private variables required for the render (drawing) process
        private float[] vertices;
        private uint[] indices;
        private int VAO, VBO, EBO;

        private Shader shader;
        private Camera camera;

        private Material material;
        private Vector3 lightPos = new Vector3(1.2f, 1.0f, 2.0f);

        public Mesh(float[] vertices, uint[] indices, Material material)
        {
            //Constructor where the model passes in the details of the mesh from the Assimp scene
            this.vertices = vertices;
            this.indices = indices;
            this.material = material;

            shader = Engine.Shader; //Setting some private variables for the public shader and camera variables
            camera = Engine.Camera; //Means that "MainForm.Camera" etc won't have to be repreatedly typed

            SetupMesh();
        }

        private void SetupMesh()
        {
            //Generating the vertex array, which'll hold the attrib pointers to different parts of the buffer
            //MUST BE GENERATED FIRST
            VAO = GL.GenVertexArray();
            GL.BindVertexArray(VAO);

            //Buffer object, which holds all of the vertex data
            VBO = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VBO);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.DynamicDraw);

            //Element buffer object, which holds the index data
            EBO = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, EBO);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.DynamicDraw);

            //Defining the attrib locations in the VAO
            int vertexLocation = shader.GetAttribLocation("aPos");
            GL.EnableVertexAttribArray(vertexLocation);
            GL.VertexAttribPointer(vertexLocation, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 0);

            int normalLocation = shader.GetAttribLocation("aNormal");
            GL.EnableVertexAttribArray(normalLocation);
            GL.VertexAttribPointer(normalLocation, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 3 * sizeof(float));

            int texCoordLocation = shader.GetAttribLocation("aTexCoords");
            GL.EnableVertexAttribArray(texCoordLocation);
            GL.VertexAttribPointer(texCoordLocation, 2, VertexAttribPointerType.Float, false, 8 * sizeof(float), 6 * sizeof(float));
        }

        public void Draw(Matrix4 transformation)
        {
            GL.BindVertexArray(VAO); //Vertex array is bound, so that OpenGL is using the right data
            shader.Use(); //Make sure that OpenGL is using the right shader
            //Activating the textures for use
            material.diffuseMap.Use(TextureUnit.Texture0);
            material.specMap.Use(TextureUnit.Texture1);

            var transform = Matrix4.Identity * transformation; //Transformation, given in the main form and passed through the model, to allow the mesh to be moved
             
            shader.SetMatrix4("transform", transform); //All the values passed into the vertex shader, for the final position values of each fragment
            shader.SetMatrix4("projection", camera.GetProjectionMatrix());
            shader.SetMatrix4("view", camera.GetViewMatrix());

            shader.SetInt("material.diffuse", 0); //Telling the shader the different attributes of the material
            shader.SetInt("material.specular", 1);
            shader.SetFloat("material.shininess", material.shininess);

            shader.SetVector3("light.ambient", new Vector3(0.2f, 0.2f, 0.2f)); //Telling the shader the different attributes of the light
            shader.SetVector3("light.diffuse", new Vector3(0.5f, 0.5f, 0.5f));
            shader.SetVector3("light.specular", new Vector3(0.5f, 0.5f, 0.5f));
            shader.SetVector3("light.position", lightPos);

            shader.SetVector3("viewPos", camera.Position); //Telling the shader what the camera's position is

            GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0); //Finally, drawing the shader
        }
    }

    public struct Material
    {
        public Texture diffuseMap;
        public Texture specMap;
        public int shininess;
    }
}

