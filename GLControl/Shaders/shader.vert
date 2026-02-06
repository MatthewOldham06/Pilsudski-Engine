#version 330 core
//Location of the attrib arrays in the VAO
layout (location = 0) in vec3 aPos;
layout (location = 1) in vec3 aNormal;
layout (location = 2) in vec2 aTexCoords;

//Taking in the transformations to the vertex data as paramaters
uniform mat4 transform;
uniform mat4 view;
uniform mat4 projection;

//Data given to the fragment shader
out vec3 normal;
out vec3 fragPos;
out vec2 texCoords;

void main()
{
//The actual position of each fragment given to OpenGL for rendering
    gl_Position = vec4(aPos, 1.0) * transform * view * projection;
    //Defining the different arrays of the vertex data for the fragment shader
    fragPos = vec3(transform * vec4(aPos, 1.0));
    normal = aNormal * mat3(transpose(inverse(transform)));;
    texCoords = aTexCoords;
}