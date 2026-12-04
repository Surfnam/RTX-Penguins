using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class Invisibility : MonoBehaviour
{
    public float duration = 10f;
    public float flickerInterval = 0.08f;
    public GameObject invisibilityEffect;

    public float TimeLeft { get; private set; }
    public bool IsInvisible => TimeLeft > 0f;
    private Renderer[] childRenderers;
    private PlayerController playerController;
    private float flickerTimer = 0f;
    private bool renderState = true;

    private struct RendererBackup
    {
        public Renderer renderer;
        public Material[] originalMaterials;
        public Material[] ghostMaterials;
    }

    private readonly List<RendererBackup> backups = new List<RendererBackup>();

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        childRenderers = GetComponentsInChildren<Renderer>(true);
    }

    private void OnEnable()
    {
        if (playerController == null) playerController = GetComponent<PlayerController>();
        if (playerController != null) playerController.OnPlayerDeath += Cancel;
    }

    private void OnDisable()
    {
        if (playerController != null) playerController.OnPlayerDeath -= Cancel;
        if (TimeLeft > 0f)
        {
            End();
        }
    }

    private void Update()
    {
        Tick(Time.deltaTime);
        if (!IsInvisible)
        {
            return;
        }

        flickerTimer += Time.deltaTime;
        if (flickerTimer >= flickerInterval)
        {
            flickerTimer = 0f;
            renderState = !renderState;
            SetRenderersVisible(renderState);
        }
    }

    public void Activate()
    {
        if (!enabled) enabled = true;

        if (childRenderers == null || childRenderers.Length == 0)
        {
            childRenderers = GetComponentsInChildren<Renderer>(true);
        }

        if (TimeLeft <= 0f)
        {
            flickerTimer = 0f;
            renderState = false; // Start immediately with a flicker pulse
            SetRenderersVisible(false);
            if (invisibilityEffect != null) invisibilityEffect.SetActive(true);
        }

        TimeLeft = duration;
    }

    public void Tick(float deltaTime)
    {
        if (TimeLeft <= 0f)
        {
            return;
        }

        TimeLeft -= deltaTime;
        if (TimeLeft <= 0f)
        {
            End();
        }
    }

    public void Cancel()
    {
        End();
    }

    private void End()
    {
        TimeLeft = 0f;
        flickerTimer = 0f;
        renderState = true;
        SetRenderersVisible(true);
        if (invisibilityEffect != null) invisibilityEffect.SetActive(false);
    }
    private void SetRenderersVisible(bool visible)
    {
        if (childRenderers == null) return;

        foreach (Renderer rend in childRenderers)
        {
            // Skip particle systems so any active VFX keep playing smoothly
            if (rend != null && !(rend is ParticleSystemRenderer))
            {
                rend.enabled = visible;
            }
        }
    }
    
    
    
   
}