using RogueAction2D.Player;
using RogueAction2D.Save;
using UnityEngine;

namespace RogueAction2D.Items
{
    public sealed class ChapterOneItemLoadout : MonoBehaviour
    {
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private PlayerArrowShooter arrowShooter;
        [SerializeField] private PlayerParry parry;
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerHealthController healthController;
        [SerializeField] private PlayerHudOverlay hudOverlay;

        private int _baseMaxHealth = -1;

        private void Awake()
        {
            ResolveReferences();
        }

        public void ApplyCollectedItemsFromSave()
        {
            ResolveReferences();
            ApplyPersistentEffects();
        }

        public bool HasCollected(ChapterOneItemId itemId)
        {
            SaveGameService save = SaveGameService.Instance;
            if (save == null)
            {
                return false;
            }

            return save.IsItemCollected(ChapterOneItems.Get(itemId).SaveKey);
        }

        public bool Collect(ChapterOneItemId itemId, bool rememberCollection = true)
        {
            if (itemId == ChapterOneItemId.None)
            {
                return false;
            }

            ResolveReferences();
            SaveGameService save = SaveGameService.Instance;
            ChapterOneItemDefinition definition = ChapterOneItems.Get(itemId);
            if (rememberCollection && save != null && save.IsItemCollected(definition.SaveKey))
            {
                return false;
            }

            ApplyImmediateEffect(itemId);

            if (rememberCollection && save != null)
            {
                save.MarkItemCollected(definition.SaveKey);
                save.CaptureSceneStateAndSave();
            }

            ApplyPersistentEffects();
            hudOverlay?.ShowItemDialog(
                definition.Title,
                definition.CategoryLabel,
                definition.FlavorText,
                definition.EffectText,
                definition.AccentColor,
                definition.PersistentEffect,
                2f);
            hudOverlay?.ShowMessage($"{definition.Title}: {definition.EffectText}", 2f);
            return true;
        }

        private void ResolveReferences()
        {
            attack ??= GetComponent<PlayerAttack>();
            chargedAttack ??= GetComponent<PlayerChargedAttack>();
            arrowShooter ??= GetComponent<PlayerArrowShooter>();
            parry ??= GetComponent<PlayerParry>();
            mover ??= GetComponent<PlayerMover>();
            healthController ??= GetComponent<PlayerHealthController>();
            hudOverlay ??= PlayerHudOverlay.Instance;
            hudOverlay ??= FindFirstObjectByType<PlayerHudOverlay>();

            if (_baseMaxHealth < 0 && healthController != null && healthController.Health != null)
            {
                _baseMaxHealth = healthController.Health.MaxHealth;
            }
        }

        private void ApplyPersistentEffects()
        {
            int lightDamageBonus = 0;
            float lightReachBonus = 0f;
            float lightKnockbackBonus = 0f;
            int chargedDamageBonus = 0;
            float chargedReachBonus = 0f;
            float chargedKnockbackBonus = 0f;
            float chargeDurationMultiplier = 1f;
            float parryBonus = 0f;
            float dashCooldownMultiplier = 1f;
            int maxHealthBonus = 0;

            if (HasCollected(ChapterOneItemId.IronThimble))
            {
                parryBonus += 0.05f;
            }

            if (HasCollected(ChapterOneItemId.KitchenForkCharm))
            {
                lightReachBonus += 0.12f;
                lightKnockbackBonus += 1.8f;
            }

            if (HasCollected(ChapterOneItemId.LicoriceKnot))
            {
                chargeDurationMultiplier *= 0.78f;
                chargedReachBonus += 0.12f;
                chargedKnockbackBonus += 1.2f;
            }

            if (HasCollected(ChapterOneItemId.HanselsRibbon))
            {
                maxHealthBonus += 1;
            }

            if (HasCollected(ChapterOneItemId.SilverTine))
            {
                lightDamageBonus += 1;
                chargedDamageBonus += 1;
                lightReachBonus += 0.08f;
                chargedReachBonus += 0.12f;
            }

            if (HasCollected(ChapterOneItemId.CrimsonCloakScrap))
            {
                dashCooldownMultiplier *= 0.82f;
            }

            attack?.SetPassiveModifiers(lightDamageBonus, lightReachBonus, lightKnockbackBonus);
            chargedAttack?.SetPassiveModifiers(chargedDamageBonus, chargedReachBonus, chargedKnockbackBonus, chargeDurationMultiplier);
            parry?.SetParryWindowBonus(parryBonus);
            mover?.SetDashCooldownMultiplier(dashCooldownMultiplier);

            if (healthController != null && healthController.Health != null)
            {
                int targetMaxHealth = Mathf.Max(1, (_baseMaxHealth < 0 ? healthController.Health.MaxHealth : _baseMaxHealth) + maxHealthBonus);
                bool restoreToFull = false;
                if (healthController.Health.MaxHealth != targetMaxHealth)
                {
                    restoreToFull = HasCollected(ChapterOneItemId.HanselsRibbon);
                }

                healthController.Health.SetMaxHealth(targetMaxHealth, restoreToFull);
            }
        }

        private void ApplyImmediateEffect(ChapterOneItemId itemId)
        {
            if (healthController == null || healthController.Health == null)
            {
                ResolveReferences();
            }

            switch (itemId)
            {
                case ChapterOneItemId.CrumbVial:
                    if (healthController != null && healthController.Health != null)
                    {
                        int healed = Mathf.Min(healthController.Health.MaxHealth, healthController.Health.CurrentHealth + 1);
                        healthController.Health.SetCurrentHealth(healed);
                    }
                    break;
                case ChapterOneItemId.SugarAppleSlice:
                    if (healthController != null && healthController.Health != null)
                    {
                        int healed = Mathf.Min(healthController.Health.MaxHealth, healthController.Health.CurrentHealth + 2);
                        healthController.Health.SetCurrentHealth(healed);
                    }
                    break;
                case ChapterOneItemId.ThreadBundle:
                    arrowShooter?.ResetCooldown();
                    break;
            }
        }
    }
}
