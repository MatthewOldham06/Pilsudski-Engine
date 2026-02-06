#version 330 core
out vec4 FragColour;

//Material structure to take in the properties from material struct
struct Material {
    sampler2D diffuse;
    sampler2D specular;
    float shininess;
};

//Light struct for light properties
struct Light {
    vec3 ambient;
    vec3 diffuse;
    vec3 specular;

    vec3 position;
};

//Uniforms for those structs
uniform Material material;
uniform Light light;

uniform vec3 viewPos;

//Taking in variables from vert shader
in vec3 normal;
in vec3 fragPos;
in vec2 texCoords;

void main()
{
    //PHONG MODEL

    //Ambient lighting, where there is no light
    vec3 ambient = light.ambient * vec3(texture(material.diffuse, texCoords));

    //Most significant part of the model, which calculates shadows
    vec3 norm = normalize(normal);
    vec3 lightDir = normalize(light.position - fragPos);
    float diff = max(dot(norm, lightDir), 0.0);
    vec3 diffuse = light.diffuse * diff * vec3(texture(material.diffuse, texCoords));

    //Calculation of highlights, particularly important for metals
    vec3 viewDir = normalize(viewPos - fragPos);
    vec3 refDir = reflect(-lightDir, norm);
    float spec = pow(max(dot(viewDir, refDir), 0.0), material.shininess);
    vec3 specular = spec * light.specular * vec3(texture(material.specular, texCoords));

    //Adding them together to return the final colour
    vec3 result = diffuse + ambient + specular;
    FragColour = vec4(result, 1.0);
}