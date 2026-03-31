using RogueAction2D.Player;
using RogueAction2D.Save;
using UnityEngine;

namespace RogueAction2D.Items
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class ChapterOneItemPickup : MonoBehaviour
    {
        [SerializeField] private ChapterOneItemId itemId;
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private SpriteRenderer glowRenderer;
        [SerializeField] private float bobAmplitude = 0.08f;
        [SerializeField] private float bobSpeed = 2.6f;
        [SerializeField] private bool rememberCollection = true;

        private Vector3 _baseBodyPosition;
        private Vector3 _baseGlowScale;

        public ChapterOneItemId ItemId => itemId;

        private void Awake()
        {
            ConfigureVisualState();
        }

        private void Start()
        {
            SaveGameService save = SaveGameService.Instance;
            if (rememberCollection && save != null && save.IsItemCollected(ChapterOneItems.Get(itemId).SaveKey))
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            if (bodyRenderer != null)
            {
                Vector3 nextPosition = _baseBodyPosition;
                nextPosition.y += Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
                bodyRenderer.transform.localPosition = nextPosition;
            }

            if (glowRenderer != null)
            {
                float pulse = 1f + (Mathf.Sin(Time.time * (bobSpeed * 0.8f)) * 0.08f);
                glowRenderer.transform.localScale = _baseGlowScale * pulse;
            }
        }

        public void Configure(ChapterOneItemId newItemId, SpriteRenderer body, SpriteRenderer glow, bool persistCollection = true)
        {
            itemId = newItemId;
            bodyRenderer = body;
            glowRenderer = glow;
            rememberCollection = persistCollection;
            ConfigureVisualState();
        }

        private void ConfigureVisualState()
        {
            if (bodyRenderer == null)
            {
                bodyRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            ChapterOneItemDefinition definition = ChapterOneItems.Get(itemId);
            if (bodyRenderer != null)
            {
                bodyRenderer.color = definition.AccentColor;
                _baseBodyPosition = bodyRenderer.transform.localPosition;
            }

            if (glowRenderer != null)
            {
                Color glow = definition.AccentColor;
                glow.a = 0.28f;
                glowRenderer.color = glow;
                _baseGlowScale = glowRenderer.transform.localScale;
            }

            Collider2D trigger = GetComponent<Collider2D>();
            if (trigger != null)
            {
                trigger.isTrigger = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerMover mover = other.GetComponent<PlayerMover>();
            if (mover == null && other.attachedRigidbody != null)
            {
                mover = other.attachedRigidbody.GetComponent<PlayerMover>();
            }

            if (mover == null)
            {
                return;
            }

            ChapterOneItemLoadout loadout = mover.GetComponent<ChapterOneItemLoadout>();
            if (loadout == null)
            {
                loadout = mover.gameObject.AddComponent<ChapterOneItemLoadout>();
            }

            if (!loadout.Collect(itemId, rememberCollection))
            {
                return;
            }

            SpawnPickupBurst();
            Destroy(gameObject);
        }

        private void SpawnPickupBurst()
        {
            ChapterOneItemDefinition definition = ChapterOneItems.Get(itemId);
            GameObject burstRoot = new($"{itemId} Burst");
            burstRoot.transform.position = transform.position + new Vector3(0f, 0.52f, 0f);

            ChapterOneItemPickupBurst burst = burstRoot.AddComponent<ChapterOneItemPickupBurst>();
            burst.Configure(definition.AccentColor);
        }
    }
}
