using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }
    [SerializeField] private float maxHealth;
    [SerializeField] private float currentHealth;
    [SerializeField] private float decreaseTime;
    [SerializeField] private GameObject HealVFX;
    [SerializeField] private Animator animator;

    private bool isPlaying;
    Coroutine healRoutine;
    Coroutine hitRoutine;

    [SerializeField] private OxygenBarJuice oxygenBar;

    private void Awake() {
        Instance = this;
    }

    void OnEnable()
    {
        Bubble.CollectBubble += TakeBubble;
        GameManager.OnStateChanged += StateHandler;
    }

    void OnDisable()
    {
        Bubble.CollectBubble -= TakeBubble;
        GameManager.OnStateChanged -= StateHandler;
    }

    private void Start()
    {
        currentHealth = maxHealth;
        HealVFX.SetActive(false);
    }

    private void StateHandler(GameState newState)
    {
        switch (newState)
        {
            case GameState.MainMenu:
                isPlaying = false;
            break;

            case GameState.Ingame:
                isPlaying = true;
            break;

            case GameState.GameOver:
                isPlaying = false;
            break;
        }
    }

    private void Update()
    {
        if (!isPlaying) return;
        // Health berkurang seiring waktu
        currentHealth -= decreaseTime * Time.deltaTime;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        CheckHealth();
    }

    private void TakeBubble(float value)
    {
        currentHealth += value;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        PlayHealVFX();
    }

    public void PlayHealVFX()
    {
        if (healRoutine != null) StopCoroutine(healRoutine);
        healRoutine = StartCoroutine(HealingAction());
        oxygenBar.Play();
    }

    private void HitVFX()
    {
        if (hitRoutine != null) StopCoroutine(hitRoutine);
        hitRoutine = StartCoroutine(HitAction());
    }

    private void CheckHealth()
    {
        if (currentHealth <= 0)
        {
            GameManager.Instance.ChangeState(GameState.GameOver);
        }
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }

    public void onHit(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        HitVFX();
    }

    IEnumerator HealingAction()
    {
        HealVFX.SetActive(false); // reset agar efek mulai dari awal
        HealVFX.SetActive(true);
        // animator.SetBool("isHealing", true);
        yield return new WaitForSeconds(1f);
        // animator.SetBool("isHealing", false);
        HealVFX.SetActive(false);
        healRoutine = null;
    }

    IEnumerator HitAction()
    {
        animator.SetBool("isHit", true);
        yield return new WaitForSeconds(0.5f);
        animator.SetBool("isHit", false);
        hitRoutine = null;
    }
}
