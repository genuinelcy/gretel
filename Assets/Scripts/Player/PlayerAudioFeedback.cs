using System;
using RogueAction2D.Inputs;
using UnityEngine;

namespace RogueAction2D.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerAudioFeedback : MonoBehaviour
    {
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private PlayerArrowShooter arrowShooter;
        [SerializeField] private PlayerParry parry;
        [SerializeField] private Transform effectAnchor;
        [SerializeField] private float movementVolume = 0.26f;
        [SerializeField] private float combatVolume = 0.34f;

        private AudioSource _movementSource;
        private AudioSource _combatSource;
        private float _nextFootstepAt;

        private PlayerMover _subscribedMover;
        private PlayerAttack _subscribedAttack;
        private PlayerChargedAttack _subscribedChargedAttack;
        private PlayerArrowShooter _subscribedArrowShooter;
        private PlayerParry _subscribedParry;

        private static AudioClip _footstepClip;
        private static AudioClip _jumpClip;
        private static AudioClip _landClip;
        private static AudioClip _dashClip;
        private static AudioClip _forkSwingClip;
        private static AudioClip _forkHitClip;
        private static AudioClip _chargeStartClip;
        private static AudioClip _chargeReleaseClip;
        private static AudioClip _chargeHitClip;
        private static AudioClip _arrowFireClip;
        private static AudioClip _arrowHitClip;
        private static AudioClip _parryStartClip;
        private static AudioClip _parrySuccessClip;
        private static AudioClip _guardBlockClip;

        private void Awake()
        {
            RefreshReferences();
            EnsureAudioSources();
        }

        private void OnEnable()
        {
            RefreshReferences();
            EnsureAudioSources();
            RefreshSubscriptions();
        }

        private void OnDisable()
        {
            UnsubscribeAll();
        }

        private void Update()
        {
            RefreshReferences();
            EnsureAudioSources();
            RefreshSubscriptions();
            UpdateFootsteps();
        }

        private void UpdateFootsteps()
        {
            if (mover == null || mover.Body == null)
            {
                return;
            }

            if (!mover.IsGrounded || mover.IsDashing)
            {
                return;
            }

            if ((attack != null && attack.IsAttackInProgress) || (chargedAttack != null && chargedAttack.IsPoseActive))
            {
                return;
            }

            float speed = Mathf.Abs(mover.Body.velocity.x);
            if (speed < 1.15f)
            {
                return;
            }

            if (Time.time < _nextFootstepAt)
            {
                return;
            }

            float interval = Mathf.Lerp(0.34f, 0.16f, Mathf.InverseLerp(1.15f, 7.8f, speed));
            float volume = Mathf.Lerp(0.18f, movementVolume, Mathf.InverseLerp(1.15f, 7.8f, speed));
            PlayMovementClip(GetFootstepClip(), volume, UnityEngine.Random.Range(0.96f, 1.04f));
            _nextFootstepAt = Time.time + interval;
        }

        private void HandleJumped()
        {
            PlayMovementClip(GetJumpClip(), movementVolume * 0.92f, UnityEngine.Random.Range(0.98f, 1.05f));
        }

        private void HandleLanded()
        {
            float impact = mover != null ? Mathf.Lerp(0.78f, 1.18f, mover.LastLandingImpact) : 1f;
            PlayMovementClip(GetLandClip(), movementVolume * impact, UnityEngine.Random.Range(0.94f, 1f));
        }

        private void HandleDashed()
        {
            PlayMovementClip(GetDashClip(), movementVolume * 0.95f, UnityEngine.Random.Range(0.97f, 1.03f));
        }

        private void HandleAttackStarted()
        {
            PlayCombatClip(GetForkSwingClip(), combatVolume * 0.92f, UnityEngine.Random.Range(0.96f, 1.03f));
        }

        private void HandleAttackConnected(int _)
        {
            float comboBoost = attack != null ? Mathf.Lerp(0.92f, 1.15f, (attack.CurrentComboStep - 1) / 2f) : 1f;
            PlayCombatClip(GetForkHitClip(), combatVolume * comboBoost, UnityEngine.Random.Range(0.94f, 1f));
        }

        private void HandleChargeStarted()
        {
            PlayCombatClip(GetChargeStartClip(), combatVolume * 0.85f, UnityEngine.Random.Range(0.95f, 1.02f));
        }

        private void HandleChargedAttackReleased()
        {
            float power = chargedAttack != null ? chargedAttack.ReleasePowerNormalized : 0f;
            PlayCombatClip(GetChargeReleaseClip(), Mathf.Lerp(combatVolume * 0.95f, combatVolume * 1.3f, power), UnityEngine.Random.Range(0.95f, 1f));
        }

        private void HandleChargedAttackConnected(int _)
        {
            float power = chargedAttack != null ? chargedAttack.ReleasePowerNormalized : 0f;
            PlayCombatClip(GetChargeHitClip(), Mathf.Lerp(combatVolume * 1.05f, combatVolume * 1.45f, power), UnityEngine.Random.Range(0.92f, 0.98f));
        }

        private void HandleArrowFired(Vector3 _, float __)
        {
            PlayCombatClip(GetArrowFireClip(), combatVolume * 0.76f, UnityEngine.Random.Range(0.98f, 1.04f));
        }

        private void HandleArrowConnected(Vector3 _, float __)
        {
            PlayCombatClip(GetArrowHitClip(), combatVolume * 0.72f, UnityEngine.Random.Range(0.95f, 1.02f));
        }

        private void HandleParryStarted()
        {
            PlayCombatClip(GetParryStartClip(), combatVolume * 0.86f, 1f);
        }

        private void HandleParrySucceeded()
        {
            PlayCombatClip(GetParrySuccessClip(), combatVolume * 1.08f, UnityEngine.Random.Range(0.98f, 1.02f));
        }

        private void HandleGuardBlocked()
        {
            PlayCombatClip(GetGuardBlockClip(), combatVolume * 0.94f, UnityEngine.Random.Range(0.96f, 1f));
        }

        private void RefreshReferences()
        {
            mover ??= GetComponent<PlayerMover>();
            attack ??= GetComponent<PlayerAttack>();
            chargedAttack ??= GetComponent<PlayerChargedAttack>();
            arrowShooter ??= GetComponent<PlayerArrowShooter>();
            parry ??= GetComponent<PlayerParry>();

            if (effectAnchor == null)
            {
                Transform found = transform.Find("EffectAnchor");
                effectAnchor = found != null ? found : transform;
            }
        }

        private void EnsureAudioSources()
        {
            if (_movementSource == null)
            {
                _movementSource = gameObject.AddComponent<AudioSource>();
                ConfigureSource(_movementSource, "Movement");
            }

            if (_combatSource == null)
            {
                _combatSource = gameObject.AddComponent<AudioSource>();
                ConfigureSource(_combatSource, "Combat");
            }
        }

        private void RefreshSubscriptions()
        {
            if (_subscribedMover != mover)
            {
                if (_subscribedMover != null)
                {
                    _subscribedMover.Jumped -= HandleJumped;
                    _subscribedMover.Landed -= HandleLanded;
                    _subscribedMover.Dashed -= HandleDashed;
                }

                _subscribedMover = mover;
                if (_subscribedMover != null && isActiveAndEnabled)
                {
                    _subscribedMover.Jumped += HandleJumped;
                    _subscribedMover.Landed += HandleLanded;
                    _subscribedMover.Dashed += HandleDashed;
                }
            }

            if (_subscribedAttack != attack)
            {
                if (_subscribedAttack != null)
                {
                    _subscribedAttack.AttackStarted -= HandleAttackStarted;
                    _subscribedAttack.AttackConnected -= HandleAttackConnected;
                }

                _subscribedAttack = attack;
                if (_subscribedAttack != null && isActiveAndEnabled)
                {
                    _subscribedAttack.AttackStarted += HandleAttackStarted;
                    _subscribedAttack.AttackConnected += HandleAttackConnected;
                }
            }

            if (_subscribedChargedAttack != chargedAttack)
            {
                if (_subscribedChargedAttack != null)
                {
                    _subscribedChargedAttack.ChargeStarted -= HandleChargeStarted;
                    _subscribedChargedAttack.ChargedAttackReleased -= HandleChargedAttackReleased;
                    _subscribedChargedAttack.ChargedAttackConnected -= HandleChargedAttackConnected;
                }

                _subscribedChargedAttack = chargedAttack;
                if (_subscribedChargedAttack != null && isActiveAndEnabled)
                {
                    _subscribedChargedAttack.ChargeStarted += HandleChargeStarted;
                    _subscribedChargedAttack.ChargedAttackReleased += HandleChargedAttackReleased;
                    _subscribedChargedAttack.ChargedAttackConnected += HandleChargedAttackConnected;
                }
            }

            if (_subscribedArrowShooter != arrowShooter)
            {
                if (_subscribedArrowShooter != null)
                {
                    _subscribedArrowShooter.ArrowFired -= HandleArrowFired;
                    _subscribedArrowShooter.ArrowConnected -= HandleArrowConnected;
                }

                _subscribedArrowShooter = arrowShooter;
                if (_subscribedArrowShooter != null && isActiveAndEnabled)
                {
                    _subscribedArrowShooter.ArrowFired += HandleArrowFired;
                    _subscribedArrowShooter.ArrowConnected += HandleArrowConnected;
                }
            }

            if (_subscribedParry != parry)
            {
                if (_subscribedParry != null)
                {
                    _subscribedParry.ParryStarted -= HandleParryStarted;
                    _subscribedParry.ParrySucceeded -= HandleParrySucceeded;
                    _subscribedParry.GuardBlocked -= HandleGuardBlocked;
                }

                _subscribedParry = parry;
                if (_subscribedParry != null && isActiveAndEnabled)
                {
                    _subscribedParry.ParryStarted += HandleParryStarted;
                    _subscribedParry.ParrySucceeded += HandleParrySucceeded;
                    _subscribedParry.GuardBlocked += HandleGuardBlocked;
                }
            }
        }

        private void UnsubscribeAll()
        {
            if (_subscribedMover != null)
            {
                _subscribedMover.Jumped -= HandleJumped;
                _subscribedMover.Landed -= HandleLanded;
                _subscribedMover.Dashed -= HandleDashed;
            }

            if (_subscribedAttack != null)
            {
                _subscribedAttack.AttackStarted -= HandleAttackStarted;
                _subscribedAttack.AttackConnected -= HandleAttackConnected;
            }

            if (_subscribedChargedAttack != null)
            {
                _subscribedChargedAttack.ChargeStarted -= HandleChargeStarted;
                _subscribedChargedAttack.ChargedAttackReleased -= HandleChargedAttackReleased;
                _subscribedChargedAttack.ChargedAttackConnected -= HandleChargedAttackConnected;
            }

            if (_subscribedArrowShooter != null)
            {
                _subscribedArrowShooter.ArrowFired -= HandleArrowFired;
                _subscribedArrowShooter.ArrowConnected -= HandleArrowConnected;
            }

            if (_subscribedParry != null)
            {
                _subscribedParry.ParryStarted -= HandleParryStarted;
                _subscribedParry.ParrySucceeded -= HandleParrySucceeded;
                _subscribedParry.GuardBlocked -= HandleGuardBlocked;
            }

            _subscribedMover = null;
            _subscribedAttack = null;
            _subscribedChargedAttack = null;
            _subscribedArrowShooter = null;
            _subscribedParry = null;
        }

        private void PlayMovementClip(AudioClip clip, float volume, float pitch)
        {
            if (clip == null || _movementSource == null)
            {
                return;
            }

            _movementSource.pitch = pitch;
            _movementSource.PlayOneShot(clip, volume);
        }

        private void PlayCombatClip(AudioClip clip, float volume, float pitch)
        {
            if (clip == null || _combatSource == null)
            {
                return;
            }

            _combatSource.pitch = pitch;
            _combatSource.PlayOneShot(clip, volume);
        }

        private static void ConfigureSource(AudioSource source, string sourceName)
        {
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            source.dopplerLevel = 0f;
            source.volume = 1f;
            source.priority = 24;
            source.name = sourceName;
        }

        private static AudioClip GetFootstepClip() => _footstepClip ??= BuildClip("GretelFootstep", 0.1f, BuildFootstepSample);
        private static AudioClip GetJumpClip() => _jumpClip ??= BuildClip("GretelJump", 0.12f, BuildJumpSample);
        private static AudioClip GetLandClip() => _landClip ??= BuildClip("GretelLand", 0.16f, BuildLandSample);
        private static AudioClip GetDashClip() => _dashClip ??= BuildClip("GretelDash", 0.14f, BuildDashSample);
        private static AudioClip GetForkSwingClip() => _forkSwingClip ??= BuildClip("GretelForkSwing", 0.14f, BuildForkSwingSample);
        private static AudioClip GetForkHitClip() => _forkHitClip ??= BuildClip("GretelForkHit", 0.15f, BuildForkHitSample);
        private static AudioClip GetChargeStartClip() => _chargeStartClip ??= BuildClip("GretelChargeStart", 0.18f, BuildChargeStartSample);
        private static AudioClip GetChargeReleaseClip() => _chargeReleaseClip ??= BuildClip("GretelChargeRelease", 0.18f, BuildChargeReleaseSample);
        private static AudioClip GetChargeHitClip() => _chargeHitClip ??= BuildClip("GretelChargeHit", 0.2f, BuildChargeHitSample);
        private static AudioClip GetArrowFireClip() => _arrowFireClip ??= BuildClip("GretelArrowFire", 0.11f, BuildArrowFireSample);
        private static AudioClip GetArrowHitClip() => _arrowHitClip ??= BuildClip("GretelArrowHit", 0.1f, BuildArrowHitSample);
        private static AudioClip GetParryStartClip() => _parryStartClip ??= BuildClip("GretelParryStart", 0.1f, BuildParryStartSample);
        private static AudioClip GetParrySuccessClip() => _parrySuccessClip ??= BuildClip("GretelParrySuccess", 0.14f, BuildParrySuccessSample);
        private static AudioClip GetGuardBlockClip() => _guardBlockClip ??= BuildClip("GretelGuardBlock", 0.12f, BuildGuardBlockSample);

        private static AudioClip BuildClip(string name, float lengthSeconds, Func<float, float> sampler)
        {
            const int sampleRate = 22050;
            int samples = Mathf.RoundToInt(sampleRate * lengthSeconds);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                data[i] = Mathf.Clamp(sampler(t), -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float BuildFootstepSample(float t)
        {
            float env = Mathf.Exp(-t * 26f);
            float thud = Mathf.Sin(2f * Mathf.PI * (82f + 18f * Mathf.Exp(-t * 18f)) * t) * 0.48f;
            float scuff = (((Mathf.PerlinNoise(t * 52f, 0.27f) - 0.5f) * 2f) * 0.14f) * Mathf.Exp(-t * 34f);
            return (thud + scuff) * env;
        }

        private static float BuildJumpSample(float t)
        {
            float env = Mathf.Exp(-t * 17f);
            float whoosh = ((Mathf.PerlinNoise(t * 40f, 0.63f) - 0.5f) * 2f) * 0.2f;
            float lift = Mathf.Sin(2f * Mathf.PI * (190f - 80f * Mathf.Clamp01(t / 0.12f)) * t) * 0.22f;
            return (whoosh + lift) * env;
        }

        private static float BuildLandSample(float t)
        {
            float env = Mathf.Exp(-t * 18f);
            float thunk = Mathf.Sin(2f * Mathf.PI * (68f + 24f * Mathf.Exp(-t * 10f)) * t) * 0.62f;
            float dirt = ((Mathf.PerlinNoise(t * 38f, 0.91f) - 0.5f) * 2f) * 0.12f * Mathf.Exp(-t * 20f);
            return (thunk + dirt) * env;
        }

        private static float BuildDashSample(float t)
        {
            float env = Mathf.Exp(-t * 14f);
            float rush = ((Mathf.PerlinNoise(t * 62f, 0.31f) - 0.5f) * 2f) * 0.24f;
            float body = Mathf.Sin(2f * Mathf.PI * (120f - 40f * t) * t) * 0.12f;
            return (rush + body) * env;
        }

        private static float BuildForkSwingSample(float t)
        {
            float env = Mathf.Exp(-t * 24f);
            float metalA = Mathf.Sin(2f * Mathf.PI * 420f * t) * 0.18f;
            float metalB = Mathf.Sin(2f * Mathf.PI * 690f * t + 0.4f) * 0.11f;
            float scrape = ((Mathf.PerlinNoise(t * 88f, 0.44f) - 0.5f) * 2f) * 0.16f;
            return (metalA + metalB + scrape) * env;
        }

        private static float BuildForkHitSample(float t)
        {
            float env = Mathf.Exp(-t * 22f);
            float thunk = Mathf.Sin(2f * Mathf.PI * (96f + 18f * Mathf.Exp(-t * 10f)) * t) * 0.58f;
            float tine = Mathf.Sin(2f * Mathf.PI * 340f * t + 0.5f) * 0.14f * Mathf.Exp(-t * 34f);
            return (thunk + tine) * env;
        }

        private static float BuildChargeStartSample(float t)
        {
            float env = Mathf.Exp(-t * 12f);
            float scrape = ((Mathf.PerlinNoise(t * 74f, 0.12f) - 0.5f) * 2f) * 0.18f;
            float metal = Mathf.Sin(2f * Mathf.PI * 260f * t) * 0.12f;
            return (scrape + metal) * env;
        }

        private static float BuildChargeReleaseSample(float t)
        {
            float env = Mathf.Exp(-t * 11f);
            float thrust = Mathf.Sin(2f * Mathf.PI * (160f - 40f * t) * t) * 0.22f;
            float whoosh = ((Mathf.PerlinNoise(t * 70f, 0.84f) - 0.5f) * 2f) * 0.2f;
            float tine = Mathf.Sin(2f * Mathf.PI * 510f * t + 0.2f) * 0.08f;
            return (thrust + whoosh + tine) * env;
        }

        private static float BuildChargeHitSample(float t)
        {
            float env = Mathf.Exp(-t * 17f);
            float thunk = Mathf.Sin(2f * Mathf.PI * 78f * t) * 0.65f;
            float metal = Mathf.Sin(2f * Mathf.PI * 300f * t + 0.6f) * 0.16f * Mathf.Exp(-t * 24f);
            return (thunk + metal) * env;
        }

        private static float BuildArrowFireSample(float t)
        {
            float env = Mathf.Exp(-t * 26f);
            float twang = Mathf.Sin(2f * Mathf.PI * 170f * t) * 0.22f;
            float stringSnap = Mathf.Sin(2f * Mathf.PI * 280f * t + 0.9f) * 0.15f;
            return (twang + stringSnap) * env;
        }

        private static float BuildArrowHitSample(float t)
        {
            float env = Mathf.Exp(-t * 28f);
            float pin = Mathf.Sin(2f * Mathf.PI * 240f * t) * 0.2f;
            float body = Mathf.Sin(2f * Mathf.PI * 120f * t) * 0.1f;
            return (pin + body) * env;
        }

        private static float BuildParryStartSample(float t)
        {
            float env = Mathf.Exp(-t * 22f);
            float shield = Mathf.Sin(2f * Mathf.PI * 210f * t) * 0.14f;
            float air = ((Mathf.PerlinNoise(t * 54f, 0.2f) - 0.5f) * 2f) * 0.08f;
            return (shield + air) * env;
        }

        private static float BuildParrySuccessSample(float t)
        {
            float env = Mathf.Exp(-t * 18f);
            float ping = Mathf.Sin(2f * Mathf.PI * 430f * t) * 0.2f;
            float glow = Mathf.Sin(2f * Mathf.PI * 215f * t + 0.4f) * 0.15f;
            return (ping + glow) * env;
        }

        private static float BuildGuardBlockSample(float t)
        {
            float env = Mathf.Exp(-t * 20f);
            float thud = Mathf.Sin(2f * Mathf.PI * 132f * t) * 0.18f;
            float shield = Mathf.Sin(2f * Mathf.PI * 250f * t + 0.4f) * 0.1f;
            return (thud + shield) * env;
        }
    }
}
