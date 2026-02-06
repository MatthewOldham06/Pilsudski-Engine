using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OpenTK.Graphics.OpenGL4;
using StbImageSharp;
using PixelFormat = OpenTK.Graphics.OpenGL4.PixelFormat;

namespace GLControl
{
    public class Texture
    {
        public readonly int Handle;
        public Texture(string path)
        {
            //Creating the texture handle, the object identifier in OpenGL
            Handle = GL.GenTexture();

            //Setting the default texture to Texture0 and binding this object to that texture
            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, Handle);

            //Image needs to be flipped as Stb loads from the top left pixel and OpenGL loads from the bottom left
            StbImage.stbi_set_flip_vertically_on_load(1);

            //Loading the image using the image loader
            bool successful = true;
            ImageResult image = new ImageResult();
            //Attempting to read the texture from file
            try
            {
                image = ImageResult.FromStream(File.OpenRead(path), ColorComponents.RedGreenBlueAlpha);
            }
            catch (Exception error)
            {
                Engine.ErrorList.Items.Add($"Error loading texture, error: {error.Message}");
                successful = false;
            }

            if (successful) 
            {
                //Uploading the image to OpenGl
                GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, image.Width, image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
            }
            else
            {
                //If the image result is false, uses a default missing texture
                image = ImageResult.FromStream(File.OpenRead("Textures/missingTexture.png"), ColorComponents.RedGreenBlueAlpha);
                GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, image.Width, image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
            }
            
            //Texture filtering needs to be set up for textures being mapped to large objects, especially with low resoloution
            //Linear blurs the pixels together when the resolution is too low, min filter being for when the texture is scaled down and mag when scaled up
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

            //Setting up texture wrapping, for when a texture runs out of space on an object and needs to adjust
            //Repeat is used here, with S being the X axis and T being the Y axis
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

            //Mipmap generation for when a smaller version of the texture is needed for objects further away
            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);
        }

        public void Use(TextureUnit unit)
        {
            //Changes the texture target bound to, allowing for multiple loaded textures at once
            GL.ActiveTexture(unit);
            GL.BindTexture(TextureTarget.Texture2D, Handle);
        }
    }
}
