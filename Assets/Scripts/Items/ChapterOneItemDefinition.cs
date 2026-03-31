using UnityEngine;

namespace RogueAction2D.Items
{
    public readonly struct ChapterOneItemDefinition
    {
        public ChapterOneItemDefinition(
            ChapterOneItemId id,
            string saveKey,
            string categoryLabel,
            string title,
            string flavorText,
            string effectText,
            Color accentColor,
            bool persistentEffect)
        {
            Id = id;
            SaveKey = saveKey;
            CategoryLabel = categoryLabel;
            Title = title;
            FlavorText = flavorText;
            EffectText = effectText;
            AccentColor = accentColor;
            PersistentEffect = persistentEffect;
        }

        public ChapterOneItemId Id { get; }
        public string SaveKey { get; }
        public string CategoryLabel { get; }
        public string Title { get; }
        public string FlavorText { get; }
        public string EffectText { get; }
        public Color AccentColor { get; }
        public bool PersistentEffect { get; }
    }

    public static class ChapterOneItems
    {
        public static ChapterOneItemDefinition Get(ChapterOneItemId itemId)
        {
            return itemId switch
            {
                ChapterOneItemId.CrumbVial => new ChapterOneItemDefinition(
                    itemId,
                    "item_crumb_vial",
                    "소모품",
                    "빵부스러기 병",
                    "헨젤이 남긴 작은 유리병. 마른 빵과 꿀 냄새가 아직 남아 있어, 끝까지 걸어가라는 약속처럼 느껴진다.",
                    "체력을 조금 즉시 회복합니다.",
                    new Color(0.82f, 0.66f, 0.38f, 1f),
                    false),
                ChapterOneItemId.SugarAppleSlice => new ChapterOneItemDefinition(
                    itemId,
                    "item_sugar_apple_slice",
                    "소모품",
                    "설탕 사과 조각",
                    "광택이 번들거리는 사탕 사과 한 조각. 너무 예뻐서 오히려 불길하다.",
                    "체력을 더 많이 즉시 회복합니다.",
                    new Color(0.92f, 0.34f, 0.28f, 1f),
                    false),
                ChapterOneItemId.IronThimble => new ChapterOneItemDefinition(
                    itemId,
                    "item_iron_thimble",
                    "유물",
                    "철 골무",
                    "마녀의 부엌에서 오랫동안 혹사당한 재봉사의 철 골무. 움푹 팬 자국마다 살아남은 시간이 눌어붙어 있다.",
                    "그레텔의 패링 판정이 조금 넓어집니다.",
                    new Color(0.74f, 0.82f, 0.88f, 1f),
                    true),
                ChapterOneItemId.ThreadBundle => new ChapterOneItemDefinition(
                    itemId,
                    "item_thread_bundle",
                    "소모품",
                    "실타래 꾸러미",
                    "손목을 묶고 입을 봉하려고 감아둔 은실 뭉치. 차갑고 매끈하다.",
                    "실 화살 준비 상태를 즉시 회복합니다.",
                    new Color(0.86f, 0.9f, 0.64f, 1f),
                    false),
                ChapterOneItemId.KitchenForkCharm => new ChapterOneItemDefinition(
                    itemId,
                    "item_kitchen_fork_charm",
                    "유물",
                    "부엌 포크 부적",
                    "부엌용 실끈에 묶인 작은 포크 장식. 그레텔은 자신의 쇠스랑을 더 단단히 쥔다.",
                    "기본 포크 찌르기의 사거리와 밀어내기가 증가합니다.",
                    new Color(0.88f, 0.82f, 0.68f, 1f),
                    true),
                ChapterOneItemId.LicoriceKnot => new ChapterOneItemDefinition(
                    itemId,
                    "item_licorice_knot",
                    "유물",
                    "감초 매듭",
                    "마녀의 사탕으로 엮은 검고 쓴 매듭. 무거운 찌르기를 준비할 때 낮게 울린다.",
                    "차징 찌르기가 더 빨리 모이고 더 깊게 파고듭니다.",
                    new Color(0.38f, 0.28f, 0.34f, 1f),
                    true),
                ChapterOneItemId.HanselsRibbon => new ChapterOneItemDefinition(
                    itemId,
                    "item_hansels_ribbon",
                    "유물",
                    "헨젤의 리본",
                    "헨젤의 소매에서 찢긴 붉은 리본. 그레텔은 이게 자신을 위해 남겨진 표식이라는 걸 안다.",
                    "최대 체력이 1 증가합니다.",
                    new Color(0.82f, 0.24f, 0.28f, 1f),
                    true),
                ChapterOneItemId.SilverTine => new ChapterOneItemDefinition(
                    itemId,
                    "item_silver_tine",
                    "유물",
                    "은빛 포크날",
                    "고급 식탁 포크에서 떨어져 나온 날 하나. 숨기기엔 가볍고, 상처 내기엔 충분히 날카롭다.",
                    "포크 공격 피해가 증가하고 사거리가 조금 늘어납니다.",
                    new Color(0.86f, 0.9f, 0.96f, 1f),
                    true),
                ChapterOneItemId.CrimsonCloakScrap => new ChapterOneItemDefinition(
                    itemId,
                    "item_crimson_cloak_scrap",
                    "유물",
                    "진홍 망토 조각",
                    "바람을 붙잡는 짙은 붉은 천 조각. 도망칠 수 있다는 약속처럼 펄럭인다.",
                    "대시 회복 시간이 줄어듭니다.",
                    new Color(0.82f, 0.18f, 0.22f, 1f),
                    true),
                ChapterOneItemId.CageKeyShard => new ChapterOneItemDefinition(
                    itemId,
                    "item_cage_key_shard",
                    "이야기 단서",
                    "새장 열쇠 파편",
                    "부러진 철 열쇠 조각. 한쪽 끝이 아직 미지근한 건, 누군가 급히 자물쇠를 열려 했다는 뜻이다.",
                    "스토리 아이템. 헨젤이 탈출하려 했던 흔적입니다.",
                    new Color(0.72f, 0.66f, 0.52f, 1f),
                    false),
                ChapterOneItemId.TornSleeveScrap => new ChapterOneItemDefinition(
                    itemId,
                    "item_torn_sleeve_scrap",
                    "이야기 단서",
                    "찢긴 소매 조각",
                    "헨젤의 옷에서 찢겨 나온 천 조각. 몸부림친 자리에 가시가 붙잡고 있었다.",
                    "스토리 아이템. 헨젤의 흔적이 더 또렷해집니다.",
                    new Color(0.66f, 0.32f, 0.28f, 1f),
                    false),
                ChapterOneItemId.NinetyNinthPlateShard => new ChapterOneItemDefinition(
                    itemId,
                    "item_ninety_ninth_plate_shard",
                    "이야기 단서",
                    "아흔아홉 번째 접시 파편",
                    "그레텔보다 먼저 온 아이를 위해 차려졌던 식탁 접시의 파편.",
                    "스토리 아이템. 마녀의 숫자를 증명하는 흔적입니다.",
                    new Color(0.9f, 0.84f, 0.7f, 1f),
                    false),
                _ => new ChapterOneItemDefinition(
                    ChapterOneItemId.None,
                    "item_none",
                    "알 수 없음",
                    "이름 없는 조각",
                    "무언가가 여기에 있지만, 마녀의 집은 그 이름을 끝내 말해주지 않는다.",
                    "효과 없음.",
                    Color.white,
                    false)
            };
        }
    }
}
