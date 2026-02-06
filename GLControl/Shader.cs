using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace GLControl
{
    public class Shader
    {
        public int Handle;
        private bool isDisposing;
        public Shader(string vertexPath, string fragPath)
        { 
            string vertexSource = File.ReadAllText(vertexPath);
            string fragSource = File.ReadAllText(fragPath);

            int VertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(VertexShader, vertexSource);

            int FragShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(FragShader, fragSource);

            GL.CompileShader(VertexShader);
            GL.GetShader(VertexShader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
                Console.Write(GL.GetShaderInfoLog(VertexShader));

            GL.CompileShader(FragShader);
            GL.GetShader(FragShader, ShaderParameter.CompileStatus, out success);
            if (success == 0)
                Console.Write(GL.GetShaderInfoLog(FragShader));

            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, VertexShader);
            GL.AttachShader(Handle, FragShader);

            GL.LinkProgram(Handle);

            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out success);
            if (success == 0)
                Console.Write(GL.GetProgramInfoLog(Handle));

            GL.DetachShader(Handle, VertexShader);
            GL.DetachShader(Handle, FragShader);
            GL.DeleteShader(VertexShader); 
            GL.DeleteShader(FragShader);
        }

        public void Use()
        {
            GL.UseProgram(Handle);
        }

        public virtual void Dispose(bool disposing)
        {
            if (!isDisposing)
            {
                GL.DeleteProgram(Handle);
                isDisposing = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~Shader()
        {
            if (!isDisposing)
                Console.WriteLine("GPU Resource Leak - Did you forget to call Dispose?");
        }

        public int GetAttribLocation(string attribName)
        {
            return GL.GetAttribLocation(Handle, attribName);
        }

        public void SetInt(string name, int value)
        {
            GL.Uniform1(GL.GetUniformLocation(Handle, name), value);
        }

        public void SetMatrix4(string name, Matrix4 data)
        {
            GL.UseProgram(Handle);
            GL.UniformMatrix4(GL.GetUniformLocation(Handle, name), true, ref data);
        }

        public void SetVector3(string name, Vector3 data)
        {
            GL.UseProgram(Handle);
            GL.Uniform3(GL.GetUniformLocation(Handle, name), data);
        }

        public void SetFloat(string name, float data)
        {
            GL.UseProgram(Handle);
            GL.Uniform1(GL.GetUniformLocation(Handle, name), data);
        }
    }
}