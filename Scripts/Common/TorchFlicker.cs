using UnityEngine;

[RequireComponent(typeof(Light))]
public class TorchFlicker : MonoBehaviour
{
    [SerializeField] private float flickerAmount = 0.3f;
    [SerializeField] private float flickerSpeed = 3f;
    [SerializeField] private float rangeAmount = 0.5f;
    private Light torchLight;
    private float baseIntensity;
    private float baseRange;
    private float seed;

    private void Awake()
    {
        torchLight = GetComponent<Light>();
        baseIntensity = torchLight.intensity;
        baseRange = torchLight.range;
        seed = Random.Range(0f, 100f);
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * flickerSpeed);
        float offset = (noise - 0.5f) * 2f;

        torchLight.intensity = baseIntensity * (1f + offset * flickerAmount);
        torchLight.range = baseRange + offset * rangeAmount;
    }
}