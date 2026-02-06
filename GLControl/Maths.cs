using Assimp;
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GLControl
{
    public static class Maths
    {
        public static float Dot(Vector2 a, Vector2 b)
        {
            return (a.X * b.X) + (a.Y * b.Y);
        }
        public static Vector3 Normalise(Vector3 vector)
        {
            //To normalise a vector you divide each component by the vectors magnitude, resulting a vector with magnitude 1
            //OpenGLs co-ordinate space operates only between -1 and 1, so this is important when giving any vectors or matricies to the renderer
            float magnitude = (float)Math.Sqrt(vector.X + vector.Y + vector.Z);
            Vector3 normalisedVector = new Vector3(vector.X / magnitude, vector.Y / magnitude, vector.Z / magnitude);
            return normalisedVector;
        }

        public static Vector3 Cross(Vector3 a, Vector3 b)
        {
            //Calculates a vector that is at a right angle to both of the given vectors
            Vector3 product = new Vector3();
            product.X = (a.Y * b.Z) - (a.Z * b.Y);
            product.Y = (a.Z * b.X) - (a.X * b.Z);
            product.Z = (a.X * b.Y) - (a.Y * b.X);
            return product;
        }

        public static Matrix4 Dot(Matrix4 a, Matrix4 b)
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

        //OpenGL therefore the 4th column is the transation vector
        //Matrix4 translationMatrix = new Matrix4(1, 0, 0, translationVec.X,
        //                                        0, 1, 0, translationVec.Y,
        //                                        0, 0, 1, translationVec.Z,
        //                                        0, 0, 0, 1);

        public static Matrix4 CreateTranslationMatrix(Vector3 oldVec, Vector3 newVec)
        {
            //A --> B = B - A
            Vector3 translationVec = newVec - oldVec;
            Matrix4 translationMatrix = Matrix4.CreateTranslation(translationVec);
            return translationMatrix;
        }

    }
}
