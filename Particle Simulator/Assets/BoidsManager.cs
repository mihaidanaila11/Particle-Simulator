using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem; 

public class BoidsManager : MonoBehaviour
{
    struct Particle
    {
        public Vector3 position;
        public Vector3 velocity;
        public Vector3 acceleration;
    }

    [Header("References")]
    public ComputeShader boidsComputeShader;
    public Material particleMaterial;

    [Header("Simulation Settings")]
    public int particleCount = 20000; 
    public float spawnRadius = 15f;

    [Header("Boids Weights")]
    public float separationWeight = 1.5f;
    public float alignmentWeight = 1.0f;
    public float cohesionWeight = 1.0f;
    public float maxSpeed = 5.0f;
    public float neighborRadius = 2.5f;
    public float targetWeight = 2.0f; 

    public Mesh particleMesh; 
    public float particleSize = 0.2f; 
    
    public float jitterProbability = 0.2f;

    [Header("UI Sliders")]
    public Slider separationSlider;
    public Slider alignmentSlider;
    public Slider cohesionSlider;
    public Slider maxSpeedSlider;
    public Slider particleSizeSlider;
    public Slider jitterProbabilitySlider;

    public Slider targetWeightSlider;

    private ComputeBuffer particleBuffer;
    private int kernelID;

    Particle[] createParticlesArray(){

        Particle[] particlesArray = new Particle[particleCount];
        
        for (int i = 0; i < particleCount; i++)
        {
            Vector2 randomPos = Random.insideUnitCircle * spawnRadius;
            Vector2 randomVel = Random.insideUnitCircle * maxSpeed;
            particlesArray[i] = new Particle
            {
                position = new Vector3(randomPos.x, randomPos.y, 0f),
                velocity = new Vector3(randomVel.x, randomVel.y, 0f),
                acceleration = Vector3.zero
            };
        }

        return particlesArray;
    }

    public void RestartSimulation()
    {
        Particle[] particlesArray = createParticlesArray();
        particleBuffer.SetData(particlesArray);
    }

    void Start()
    {  
        particleBuffer = new ComputeBuffer(particleCount, 36);
        Particle[] particlesArray = createParticlesArray();

        
        particleBuffer.SetData(particlesArray);

        
        kernelID = boidsComputeShader.FindKernel("CSMain");
        boidsComputeShader.SetBuffer(kernelID, "particleBuffer", particleBuffer);
        
        
        particleMaterial.SetBuffer("particleBuffer", particleBuffer);
    }

    void Update()
    {
        if (separationSlider != null) separationWeight = separationSlider.value;
        if (alignmentSlider != null) alignmentWeight = alignmentSlider.value;
        if (cohesionSlider != null) cohesionWeight = cohesionSlider.value;
        if (maxSpeedSlider != null) maxSpeed = maxSpeedSlider.value;
        if (particleSizeSlider != null) particleSize = particleSizeSlider.value;
        if (jitterProbabilitySlider != null) jitterProbability = jitterProbabilitySlider.value;
        if (targetWeightSlider != null) targetWeight = targetWeightSlider.value;

        boidsComputeShader.SetFloat("deltaTime", Time.deltaTime);
        boidsComputeShader.SetFloat("separationWeight", separationWeight);
        boidsComputeShader.SetFloat("alignmentWeight", alignmentWeight);
        boidsComputeShader.SetFloat("cohesionWeight", cohesionWeight);
        boidsComputeShader.SetFloat("maxSpeed", maxSpeed);
        boidsComputeShader.SetFloat("neighborRadius", neighborRadius);
        boidsComputeShader.SetInt("particleCount", particleCount);
        boidsComputeShader.SetFloat("jitterProbability", jitterProbability);
        boidsComputeShader.SetFloat("targetWeight", targetWeight);


        Vector3 mouseWorldPos = Vector3.zero;
        float currentClickForce = 0f;

        if (Mouse.current != null)
        {
            
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            
            
            mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 10f));
            mouseWorldPos.z = 0f;

            
            if (Mouse.current.leftButton.isPressed && mouseWorldPos.x <= 5.0f)
            {
                currentClickForce = targetWeight;
            }
        }

        
        boidsComputeShader.SetVector("targetPosition", mouseWorldPos);
        Debug.Log("Mouse World Position: " + mouseWorldPos + " | Click Force: " + currentClickForce);
        boidsComputeShader.SetFloat("targetWeight", currentClickForce);


        
        
        int threadGroups = Mathf.CeilToInt(particleCount / 256f);
        boidsComputeShader.Dispatch(kernelID, threadGroups, 1, 1);

        
        particleMaterial.SetFloat("_ParticleSize", particleSize);

        
        Graphics.DrawMeshInstancedProcedural(particleMesh, 0, particleMaterial, new Bounds(Vector3.zero, Vector3.one * 1000f), particleCount);
    }

    void OnRenderObject()
    {
        
        particleMaterial.SetPass(0);
        Graphics.DrawProceduralNow(MeshTopology.Points, particleCount, 1);
    }

    void OnDestroy()
    {
        
        if (particleBuffer != null)
        {
            particleBuffer.Release();
        }
    }
}