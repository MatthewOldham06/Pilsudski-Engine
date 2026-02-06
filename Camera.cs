using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLControl
{
    public class Camera
    {
        private Vector3 up = Vector3.UnitY, front = -Vector3.UnitZ, right = Vector3.UnitX;
        private float fov = MathHelper.PiOver2;
        public Camera(Vector3 position, float aspectRatio)
        {
            Position = position;
            AspectRatio = aspectRatio;
        }

        public Vector3 Position { get; set; }
        public float AspectRatio { get; set; }
        public Vector3 Up => up;
        public Vector3 Front => front;
        public Vector3 Right => right;
        public float FOV
        {
            get => MathHelper.RadiansToDegrees(fov);
            set
            {
                fov = MathHelper.DegreesToRadians(Math.Clamp(value, 25, 90));
            }
        }

        public Matrix4 GetViewMatrix()
        {
            return Matrix4.LookAt(Position, Position + front, up);
        }

        public Matrix4 GetProjectionMatrix()
        {
            return Matrix4.CreatePerspectiveFieldOfView(fov, AspectRatio, 0.01f, 100f);
        }
    }
}
