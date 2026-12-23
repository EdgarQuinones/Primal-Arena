using UnityEngine;
using UnityEngine.UI;

public class PlayerAbilityIcon : MonoBehaviour
{
    [SerializeField] private Image playerAbility1Icon, playerAbility2Icon;
    private PlayerCombat playerCombat;

    private void Start()
    {
        playerCombat = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
    }

    private void Update()
    {
        float remainingTime = playerCombat.attack1Next - Time.time;
        float remainingDividedByCD = remainingTime / playerCombat.attack1Cooldown;
        playerAbility1Icon.fillAmount = Mathf.Clamp01(1f - remainingDividedByCD);

        remainingTime = playerCombat.attack2Next - Time.time;
        remainingDividedByCD = remainingTime / playerCombat.attack2Cooldown;
        playerAbility2Icon.fillAmount = Mathf.Clamp01(1f - remainingDividedByCD);
    }
}
