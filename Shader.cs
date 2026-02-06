using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace GLControl
{
    public class Shader
    {
        public int Handle;
        private bool disposed;
        public Shader(string vertPath, string fragPath)
        {
            string vertSource = File.ReadAllText(vertPath), fragSource = File.ReadAllText(fragPath);
            int VertShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(VertShader, vertSource);
            int FragShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(FragShader, fragSource);

            GL.CompileShader(VertShader);
            GL.GetShader(VertShader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
                Console.Write(GL.GetShaderInfoLog(VertShader));

            GL.CompileShader(FragShader);
            GL.GetShader(FragShader, ShaderParameter.CompileStatus, out success);
            if (success == 0)
                Console.Write(GL.GetShaderInfoLog(FragShader));

            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, VertShader);
            GL.AttachShader(Handle, FragShader);
            GL.LinkProgram(Handle);
            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out success);
            if (success == 0)
                Console.Write(GL.GetProgramInfoLog(Handle));

            GL.DetachShader(Handle, VertShader);
            GL.DetachShader(Handle, FragShader);
            GL.DeleteShader(VertShader);
            GL.DeleteShader(FragShader);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                GL.DeleteProgram(Handle);
                disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~Shader()
        {
            if (!disposed)
                Console.WriteLine("GPU Memory Resource Leak - Did you forget to call Dispose?");
        }

        public void Use() { GL.UseProgram(Handle); }
        public int GetAttribLocation(string attribName) { return GL.GetAttribLocation(Handle, attribName);  }

        public void SetMatrix4(string uniformName, Matrix4 data)
        {
            GL.UseProgram(Handle);
            GL.UniformMatrix4(GL.GetUniformLocation(Handle, uniformName), true, ref data);
        }
        public void SetVector3(string uniformName, Vector3 data) 
        {
            GL.UseProgram(Handle);
            GL.Uniform3(GL.GetUniformLocation(Handle, uniformName), data);
        }
    }
}
