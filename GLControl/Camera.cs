using OpenTK.Graphics.OpenGL;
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
            get
            {
                return MathHelper.RadiansToDegrees(fov);
            }
            set
            {
                fov = MathHelper.DegreesToRadians(Math.Clamp(value, 10f, 300f));
            }
        }

        private Vector3 Normalise(Vector3 vector)
        {
            //To normalise a vector you divide each component by the vectors magnitude, resulting a vector with magnitude 1
            //OpenGLs co-ordinate space operates only between -1 and 1, so this is important when giving any vectors or matricies to the renderer
            float magnitude = (float)Math.Sqrt(vector.X + vector.Y + vector.Z);
            Vector3 normalisedVector = new Vector3(vector.X / magnitude, vector.Y / magnitude, vector.Z / magnitude);
            return normalisedVector;
        }

        private Vector3 Cross(Vector3 a, Vector3 b)
        {
            //Calculates a vector that is at a right angle to both of the given vectors
            Vector3 product = new Vector3();
            product.X = (a.Y * b.Z) - (a.Z * b.Y);
            product.Y = (a.Z * b.X) - (a.X * b.Z);
            product.Z = (a.X * b.Y) - (a.Y * b.X);
            return product;
        }

        private Matrix4 Dot(Matrix4 a, Matrix4 b)
        {
            //Multiplies two matricies together
            Matrix4 returnMatrix = new Matrix4();

            returnMatrix.Row0.X = (a.Row0.X * b.Row0.X) + (a.Row0.Y * b.Row1.X) + (a.Row0.Z * b.Row2.X) + (a.Row0.W * b.Row3.X); //first row
            returnMatrix.Row0.Y = (a.Row0.X * b.Row0.Y) + (a.Row0.Y * b.Row1.Y) + (a.Row0.Z * b.Row2.Y) + (a.Row0.W * b.Row3.Y);
            returnMatrix.Row0.Z = (a.Row0.X * b.Row0.Z) + (a.Row0.Y * b.Row1.Z) + (a.Row0.Z * b.Row2.Z) + (a.Row0.W * b.Row3.Z);
            returnMatrix.Row0.W = (a.Row0.X * b.Row0.W) + (a.Row0.Y * b.Row1.W) + (a.Row0.Z * b.Row2.W) + (a.Row0.W * b.Row3.W);

            returnMatrix.Row1.X = (a.Row1.X * b.Row0.X) + (a.Row1.Y * b.Row1.X) + (a.Row1.Z * b.Row2.X) + (a.Row1.W * b.Row3.X); //second row
            returnMatrix.Row1.Y = (a.Row1.X * b.Row0.Y) + (a.Row1.Y * b.Row1.Y) + (a.Row1.Z * b.Row2.Y) + (a.Row1.W * b.Row3.Y);
            returnMatrix.Row1.Z = (a.Row1.X * b.Row0.Z) + (a.Row1.Y * b.Row1.Z) + (a.Row1.Z * b.Row2.Z) + (a.Row1.W * b.Row3.Z);
            returnMatrix.Row1.W = (a.Row1.X * b.Row0.W) + (a.Row1.Y * b.Row1.W) + (a.Row1.Z * b.Row2.W) + (a.Row1.W * b.Row3.W);

            returnMatrix.Row2.X = (a.Row2.X * b.Row0.X) + (a.Row2.Y * b.Row1.X) + (a.Row2.Z * b.Row2.X) + (a.Row2.W * b.Row3.X); //third row
            returnMatrix.Row2.Y = (a.Row2.X * b.Row0.Y) + (a.Row2.Y * b.Row1.Y) + (a.Row2.Z * b.Row2.Y) + (a.Row2.W * b.Row3.Y);
            returnMatrix.Row2.Z = (a.Row2.X * b.Row0.Z) + (a.Row2.Y * b.Row1.Z) + (a.Row2.Z * b.Row2.Z) + (a.Row2.W * b.Row3.Z);
            returnMatrix.Row2.W = (a.Row2.X * b.Row0.W) + (a.Row2.Y * b.Row1.W) + (a.Row2.Z * b.Row2.W) + (a.Row2.W * b.Row3.W);

            returnMatrix.Row3.X = (a.Row3.X * b.Row0.X) + (a.Row3.Y * b.Row1.X) + (a.Row3.Z * b.Row2.X) + (a.Row3.W * b.Row3.X); //fourth row
            returnMatrix.Row3.Y = (a.Row3.X * b.Row0.Y) + (a.Row3.Y * b.Row1.Y) + (a.Row3.Z * b.Row2.Y) + (a.Row3.W * b.Row3.Y);
            returnMatrix.Row3.Z = (a.Row3.X * b.Row0.Z) + (a.Row3.Y * b.Row1.Z) + (a.Row3.Z * b.Row2.Z) + (a.Row3.W * b.Row3.Z);
            returnMatrix.Row3.W = (a.Row3.X * b.Row0.W) + (a.Row3.Y * b.Row1.W) + (a.Row3.Z * b.Row2.W) + (a.Row3.W * b.Row3.W);

            return returnMatrix;
        }

        public Matrix4 GetViewMatrix()
        {
            //The vector of the camera front is the eye minus the target, eye being the cameras position and the target being just in front of the camera
            //The target (front) will always be unit Z (transformed by any possible rotations, but the camera doesnt rotate so this isn't an issue)
            //since that will be just in front of the camera
            Vector3 cameraFront = Position - (front + Position);
            //The vector needs to be normalised to make sure it remains within the clip space of OpenGL 
            cameraFront = Normalise(cameraFront);

            //Next section is doing the cross product of the direction vector and any vector that points up in world space, to get the right vector
            //Up needs to go first in order to get the vector to point in the position X direction
            Vector3 cameraRight = Cross(up, cameraFront);
            //Normalise the vector again, keep it within OpenGL clip space
            cameraRight = Normalise(cameraRight);

            //Finally need to do a cross product to get the up vector relative to the camera (clip space), again using a cross product.
            //This'll be a cross product between the camera direction and then the right vector
            Vector3 cameraUp = Cross(cameraFront, cameraRight);
            //No need to normalise this vector as it's already in the OpenGL clip space, due to using the previous two already normalised vectors

            //Next is to make the orientation matrix, or the matrix that contains the cameras position, and when a matrix is multiplied by this the world is
            //orientated to be aligned with the camera, therefore it's called the orientation matrix
            Matrix4 orientationMatrix = new Matrix4();
            {
                orientationMatrix.Row0.X = cameraRight.X; //first row
                orientationMatrix.Row0.Y = up.X;
                orientationMatrix.Row0.Z = cameraFront.X;
                orientationMatrix.Row0.W = 0;

                orientationMatrix.Row1.X = cameraRight.Y; //second row
                orientationMatrix.Row1.Y = cameraUp.Y;
                orientationMatrix.Row1.Z = cameraFront.Y;
                orientationMatrix.Row1.W = 0;

                orientationMatrix.Row2.X = cameraRight.Z; //third row 
                orientationMatrix.Row2.Y = cameraUp.Z;
                orientationMatrix.Row2.Z = cameraFront.Z;
                orientationMatrix.Row2.W = 0;

                orientationMatrix.Row3.X = 0; //fourth row
                orientationMatrix.Row3.Y = 0;
                orientationMatrix.Row3.Z = 0;
                orientationMatrix.Row3.W = 1;
            }

            //Then setting up the position matrix, which is a matrix of the cameras current position
            //The camera vector is flipped
            Matrix4 positionMatrix = new Matrix4();
            {
                positionMatrix.Row0.X = 1; //first row
                positionMatrix.Row0.Y = 0;
                positionMatrix.Row0.Z = 0;
                positionMatrix.Row0.W = 0;

                positionMatrix.Row1.X = 0; //second row
                positionMatrix.Row1.Y = 1;
                positionMatrix.Row1.Z = 0;
                positionMatrix.Row1.W = 0;

                positionMatrix.Row2.X = 0;
                positionMatrix.Row2.Y = 0;
                positionMatrix.Row2.Z = 1;
                positionMatrix.Row2.W = 0;

                positionMatrix.Row3.X = -Position.X;
                positionMatrix.Row3.Y = -Position.Y;
                positionMatrix.Row3.Z = -Position.Z;
                positionMatrix.Row3.W = 1;
            }

            //Finally, finally building the view matrix
            return Dot(orientationMatrix, positionMatrix);

            #region old method

            /*
            First need to calculate the magnitude of each vector
            double upMagnitude = Math.Sqrt(Math.Pow(up.X, 2) + Math.Pow(up.Y, 2) + Math.Pow(up.Z, 2));
            double frontMagnitude = Math.Sqrt(Math.Pow(direction.X, 2) + Math.Pow(direction.Y, 2) + Math.Pow(direction.Z, 2));
            Then the sin of the angle between the up and front

            medium.Row0.X = right.X; //first row
            medium.Row0.Y = right.Y;
            medium.Row0.Z = right.Z;
            medium.Row0.W = 0;

            medium.Row1.X = cameraUp.X; //second row
            medium.Row1.Y = cameraUp.Y;
            medium.Row1.Z = cameraUp.Z;
            medium.Row1.W = 0;

            medium.Row2.X = direction.X; //third row 
            medium.Row2.Y = direction.Y;
            medium.Row2.Z = direction.Z;
            medium.Row2.W = 0;

            medium.Row3.X = 0; //fourth row
            medium.Row3.Y = 0;
            medium.Row3.Z = 0;
            medium.Row3.W = 1;

            Matrix4 result = new Matrix4();
            result.Row0.X = right.X;
            result.Row0.Y = cameraUp.X;
            result.Row0.Z = direction.X;
            result.Row0.W = 0f;
            result.Row1.X = right.Y;
            result.Row1.Y = cameraUp.Y;
            result.Row1.Z = direction.Y;
            result.Row1.W = 0f;
            result.Row2.X = right.Z;
            result.Row2.Y = cameraUp.Z;
            result.Row2.Z = direction.Z;
            result.Row2.W = 0f;
            //result.Row3.X = cameraPos.X;
            //result.Row3.Y = cameraPos.Y;
            //result.Row3.Z = cameraPos.Z;
            //result.Row3.W = 1f;
            result.Row3.X = 0f - (right.X * Position.X + right.Y * Position.Y + right.Z * Position.Z);
            result.Row3.Y = 0f - (cameraUp.X * Position.X + cameraUp.Y * Position.Y + cameraUp.Z * Position.Z);
            result.Row3.Z = 0f - (direction.X * Position.X + direction.Y * Position.Y + direction.Z * Position.Z);
            result.Row3.W = 1f;

            //return result;  */
            #endregion
        }

        public Matrix4 GetProjectionMatrix()
        {
            //Builds a projection matrix based on the OpenGL projection matrix formula

            //Setting the values for near and far distances of the frustum
            float far = 30f;
            float near = 0.5f;

            //Setting up the projection matrix
            Matrix4 projectionMatrix = new Matrix4();

            {       
                //First row
                projectionMatrix.Row0.X = 1.0f / (AspectRatio * MathF.Tan(fov / 2.0f));
                projectionMatrix.Row0.Y = 0;
                projectionMatrix.Row0.Z = 0;
                projectionMatrix.Row0.W = 0;

                //Second row
                projectionMatrix.Row1.X = 0;
                projectionMatrix.Row1.Y = 1.0f / MathF.Tan(fov / 2.0f);
                projectionMatrix.Row1.Z = 0;
                projectionMatrix.Row1.W = 0;

                //Third row
                projectionMatrix.Row2.X = 0;
                projectionMatrix.Row2.Y = 0;
                projectionMatrix.Row2.Z = (-(far + near)) / (far - near);
                projectionMatrix.Row2.W = (-2 * far * near) / (far - near);

                //Fourth row
                projectionMatrix.Row3.X = 0;
                projectionMatrix.Row3.Y = 0;
                projectionMatrix.Row3.Z = -1f;
                projectionMatrix.Row3.W = 0;
            }

            return projectionMatrix;
        }
    }
}
