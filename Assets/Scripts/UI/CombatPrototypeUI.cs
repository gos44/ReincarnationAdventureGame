using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using Isthyl.Combat;
using Isthyl.Core;
using Isthyl.Data;

namespace Isthyl.UI
{
    public class CombatUIViews
    {
        // Root screens
        public GameObject CreationPanel;
        public GameObject CombatPanel;

        // Creation Screen
        public InputField NameInput;
        public Dictionary<ClassType, Button> ClassButtons = new Dictionary<ClassType, Button>();
        public GameObject AffinitiesSection;
        public Text AffinitiesTitle;
        public Dictionary<ElementType, Button> AffinityButtons = new Dictionary<ElementType, Button>();
        public Dictionary<OriginType, Button> OriginButtons = new Dictionary<OriginType, Button>();
        public Text OriginSummaryText;
        public Dictionary<ReincarnationAbilityType, Button> AbilityButtons = new Dictionary<ReincarnationAbilityType, Button>();
        public GameObject LineageSection;
        public Dictionary<BeastLineageType, Button> LineageButtons = new Dictionary<BeastLineageType, Button>();
        public GameObject ArsenalPathSection;
        public Dictionary<ArsenalPathType, Button> ArsenalPathButtons = new Dictionary<ArsenalPathType, Button>();
        public Slider TestLevelSlider;
        public Text TestLevelLabel;
        public Dictionary<int, Button> EnemyChoiceButtons = new Dictionary<int, Button>();
        public Text CreationPreviewText;
        public Button StartCombatButton;

        // Combat Top Bar
        public Text RoundHeaderText;
        public Text TurnOrderText;
        public List<Button> CombatEnemySwitchButtons = new List<Button>();
        public Button ReturnToCreationButton;

        // Player Card
        public Text PlayerNameText;
        public Text PlayerMetaText;
        public Text PlayerSoulChargesText;
        public RectTransform PlayerHpFill;
        public Text PlayerHpText;
        public RectTransform PlayerResFill;
        public Text PlayerResText;
        public Text PlayerStatsText;
        public Text PlayerStatusesText;
        public Text PlayerBeastsText;

        // Enemy Card
        public Text EnemyNameText;
        public Text EnemyMetaText;
        public RectTransform EnemyHpFill;
        public Image EnemyHpFillImage;
        public Text EnemyHpText;
        public Text EnemyCaptureBadgeText;
        public Text EnemyStatsText;
        public Text EnemyStatusesText;

        // Log
        public ScrollRect LogScrollRect;
        public Text LogText;

        // Action Bar
        public Button AttackButton;
        public Button SkillsButton;
        public Button SpellsButton;
        public Text SpellsButtonText;
        public Button BackpackButton;
        public Button FleeButton;
        public Text FleeButtonText;

        // Submenu / Post-combat
        public Text SubmenuTitleText;
        public Transform SubmenuContent;
        public ScrollRect SubmenuScrollRect;

        public Font DefaultFont;
        public Sprite WhiteSprite;
    }

    /// <summary>
    /// Controller binding the procedural UnityEngine.UI prototype screens to CharacterStats and CombatManager.
    /// </summary>
    public class CombatPrototypeUI : MonoBehaviour
    {
        private enum SubmenuTab
        {
            Skills,
            Spells,
            Backpack,
            Shop
        }

        private CombatUIViews _views;
        private CombatManager _combatManager;
        private CharacterStats _player;
        private List<EnemyData> _enemies;
        private CharacterCreationConfig _config;
        private int _selectedEnemyIndex;
        private SubmenuTab _activeTab = SubmenuTab.Skills;

        private static readonly Color ColSelected = new Color(0.24f, 0.52f, 0.78f, 1f);
        private static readonly Color ColUnselected = new Color(0.18f, 0.21f, 0.27f, 1f);
        private static readonly Color ColDisabled = new Color(0.13f, 0.14f, 0.17f, 0.7f);
        private static readonly Color ColHighlightCapture = new Color(0.85f, 0.65f, 0.15f, 1f);
        private static readonly Color ColEnemyHpNormal = new Color(0.78f, 0.22f, 0.22f, 1f);
        private static readonly Color ColEnemyHpCapturable = new Color(0.95f, 0.72f, 0.12f, 1f);

        public void Initialize(CombatUIViews views)
        {
            _views = views;
            _enemies = IsthylCatalog.CreateTestEnemies();
            _config = new CharacterCreationConfig
            {
                CharacterName = "Kaelen",
                Class = ClassType.Warrior,
                Affinities = new List<ElementType> { ElementType.Fire, ElementType.Lightning },
                Origin = OriginType.Noble,
                ReincarnationAbility = ReincarnationAbilityType.TimeControl,
                BeastLineage = BeastLineageType.Kitsune,
                ArsenalPath = ArsenalPathType.Offensive,
                LevelOverride = 0
            };

            _combatManager = new CombatManager();
            _combatManager.OnCombatUpdated += RefreshCombatScreen;
            _combatManager.OnCombatFinished += HandleCombatFinished;

            BindCreationEvents();
            BindCombatActionEvents();

            ShowCreationScreen();
        }

        private void OnDestroy()
        {
            if (_combatManager != null)
            {
                _combatManager.OnCombatUpdated -= RefreshCombatScreen;
                _combatManager.OnCombatFinished -= HandleCombatFinished;
            }
        }

        private void BindCreationEvents()
        {
            if (_views.NameInput != null)
            {
                _views.NameInput.text = _config.CharacterName;
                _views.NameInput.onValueChanged.AddListener(val =>
                {
                    _config.CharacterName = val;
                    RefreshCreationScreen();
                });
            }

            foreach (var kv in _views.ClassButtons)
            {
                ClassType captured = kv.Key;
                kv.Value.onClick.AddListener(() =>
                {
                    _config.Class = captured;
                    RefreshCreationScreen();
                });
            }

            foreach (var kv in _views.AffinityButtons)
            {
                ElementType captured = kv.Key;
                kv.Value.onClick.AddListener(() => ToggleAffinity(captured));
            }

            foreach (var kv in _views.OriginButtons)
            {
                OriginType captured = kv.Key;
                kv.Value.onClick.AddListener(() =>
                {
                    _config.Origin = captured;
                    RefreshCreationScreen();
                });
            }

            foreach (var kv in _views.AbilityButtons)
            {
                ReincarnationAbilityType captured = kv.Key;
                kv.Value.onClick.AddListener(() =>
                {
                    _config.ReincarnationAbility = captured;
                    RefreshCreationScreen();
                });
            }

            foreach (var kv in _views.LineageButtons)
            {
                BeastLineageType captured = kv.Key;
                kv.Value.onClick.AddListener(() =>
                {
                    _config.BeastLineage = captured;
                    RefreshCreationScreen();
                });
            }

            foreach (var kv in _views.ArsenalPathButtons)
            {
                ArsenalPathType captured = kv.Key;
                kv.Value.onClick.AddListener(() =>
                {
                    _config.ArsenalPath = captured;
                    RefreshCreationScreen();
                });
            }

            if (_views.TestLevelSlider != null)
            {
                _views.TestLevelSlider.minValue = 0;
                _views.TestLevelSlider.maxValue = 50;
                _views.TestLevelSlider.wholeNumbers = true;
                _views.TestLevelSlider.value = 0;
                _views.TestLevelSlider.onValueChanged.AddListener(val =>
                {
                    _config.LevelOverride = Mathf.RoundToInt(val);
                    RefreshCreationScreen();
                });
            }

            foreach (var kv in _views.EnemyChoiceButtons)
            {
                int idx = kv.Key;
                kv.Value.onClick.AddListener(() =>
                {
                    _selectedEnemyIndex = idx;
                    RefreshCreationScreen();
                });
            }

            _views.StartCombatButton.onClick.AddListener(StartNewPlaythroughCombat);
        }

        private void BindCombatActionEvents()
        {
            _views.ReturnToCreationButton.onClick.AddListener(ShowCreationScreen);

            for (int i = 0; i < _views.CombatEnemySwitchButtons.Count; i++)
            {
                int idx = i;
                _views.CombatEnemySwitchButtons[i].onClick.AddListener(() => SwitchEnemyAndStartCombat(idx));
            }

            _views.AttackButton.onClick.AddListener(() => _combatManager.ExecutePlayerBasicAttack());
            _views.SkillsButton.onClick.AddListener(() =>
            {
                _activeTab = SubmenuTab.Skills;
                RebuildSubmenu();
            });
            _views.SpellsButton.onClick.AddListener(() =>
            {
                if (_player != null && _player.Class == ClassType.Mage)
                {
                    _activeTab = SubmenuTab.Spells;
                    RebuildSubmenu();
                }
            });
            _views.BackpackButton.onClick.AddListener(() =>
            {
                _activeTab = SubmenuTab.Backpack;
                RebuildSubmenu();
            });
            _views.FleeButton.onClick.AddListener(() => _combatManager.ExecutePlayerFlee());
        }

        private void ToggleAffinity(ElementType element)
        {
            if (_config.Affinities.Contains(element))
            {
                if (_config.Affinities.Count > 1)
                {
                    _config.Affinities.Remove(element);
                }
            }
            else if (_config.Affinities.Count < 4)
            {
                _config.Affinities.Add(element);
            }

            RefreshCreationScreen();
        }

        private void ShowCreationScreen()
        {
            _views.CreationPanel.SetActive(true);
            _views.CombatPanel.SetActive(false);
            RefreshCreationScreen();
        }

        private void RefreshCreationScreen()
        {
            foreach (var kv in _views.ClassButtons)
            {
                SetButtonHighlight(kv.Value, kv.Key == _config.Class);
            }

            bool isMage = _config.Class == ClassType.Mage;
            _views.AffinitiesSection.SetActive(isMage);
            if (isMage)
            {
                _views.AffinitiesTitle.text = $"Afinidades Elementales ({_config.Affinities.Count}/4 máx.):";
                foreach (var kv in _views.AffinityButtons)
                {
                    bool selected = _config.Affinities.Contains(kv.Key);
                    SetButtonHighlight(kv.Value, selected);
                    kv.Value.interactable = selected || _config.Affinities.Count < 4;
                }
            }

            foreach (var kv in _views.OriginButtons)
            {
                SetButtonHighlight(kv.Value, kv.Key == _config.Origin);
            }
            _views.OriginSummaryText.text = IsthylCatalog.GetOriginSummary(_config.Origin, _config.Class);

            foreach (var kv in _views.AbilityButtons)
            {
                SetButtonHighlight(kv.Value, kv.Key == _config.ReincarnationAbility);
            }

            _views.LineageSection.SetActive(_config.ReincarnationAbility == ReincarnationAbilityType.BestialDivineBody);
            foreach (var kv in _views.LineageButtons)
            {
                SetButtonHighlight(kv.Value, kv.Key == _config.BeastLineage);
            }

            _views.ArsenalPathSection.SetActive(_config.ReincarnationAbility == ReincarnationAbilityType.AbsoluteArsenalMastery);
            foreach (var kv in _views.ArsenalPathButtons)
            {
                SetButtonHighlight(kv.Value, kv.Key == _config.ArsenalPath);
            }

            foreach (var kv in _views.EnemyChoiceButtons)
            {
                SetButtonHighlight(kv.Value, kv.Key == _selectedEnemyIndex);
            }

            // Build temporary preview character using exact production rules
            CharacterStats preview = CharacterStats.CreatePlayer(_config);
            int naturalLevel = (_config.Origin == OriginType.Noble && _config.Class == ClassType.Warrior) ? 2 : 1;
            _views.TestLevelLabel.text = _config.LevelOverride == 0
                ? $"Nivel de inicio: Natural (Nv. {naturalLevel} — {preview.RankName})"
                : $"Nivel de prueba: Nv. {preview.Level} ({preview.RankName})";

            var sb = new StringBuilder();
            sb.AppendLine($"<b>{preview.Name}</b> — {IsthylCatalog.GetClassName(preview.Class)} | Origen: {IsthylCatalog.GetOriginName(preview.Origin)}");
            sb.AppendLine($"Nivel {preview.Level} ({preview.RankName}) | Cargas del Alma: {preview.SoulCharges}/{preview.MaxSoulCharges} | Monedas: {preview.Coins}");
            sb.AppendLine($"HP: <b>{preview.MaxHP}</b>   |   {preview.ResourceLabel}: <b>{preview.MaxResource}</b>   |   VEL: <b>{preview.GetEffectiveSpeed()}</b>");
            sb.AppendLine($"F. Física: {preview.PhysicalAttack} | F. Mágica: {preview.MagicAttack} | Def. Fís: {preview.PhysicalDefense} | Def. Mág: {preview.MagicDefense}");
            sb.AppendLine($"Crítico: {preview.CritChance * 100f:0.#}% ({preview.CritDamageMultiplier:0.##}x) | Res Fís/Mág/Elem: {preview.PhysicalResistance * 100f:0}%/{preview.MagicResistance * 100f:0}%/{preview.ElementalResistance * 100f:0}%");
            sb.AppendLine($"Equipo: {preview.Weapon?.Name ?? "-"}, {preview.Armor?.Name ?? "-"}, {preview.Accessory?.Name ?? "-"}");
            sb.AppendLine($"Habilidad Reencarnado: {preview.Passives.ActiveFormName} — {preview.Passives.Summary}");

            if (preview.Class == ClassType.Mage)
            {
                sb.Append("Hechizos iniciales: ");
                var spellNames = new List<string>();
                foreach (var s in preview.KnownSkills)
                {
                    if (s.Category == SkillCategory.MageSpell) spellNames.Add(s.Name);
                }
                sb.AppendLine(string.Join(", ", spellNames));
            }
            else
            {
                sb.AppendLine("Técnicas de Aura: Tajo de Aura, Guardia Férrea, Golpe Atronador, Pulso Vital");
            }

            _views.CreationPreviewText.text = sb.ToString();
        }

        private void StartNewPlaythroughCombat()
        {
            _player = CharacterStats.CreatePlayer(_config);
            _activeTab = _player.Class == ClassType.Mage ? SubmenuTab.Spells : SubmenuTab.Skills;

            _views.CreationPanel.SetActive(false);
            _views.CombatPanel.SetActive(true);

            _combatManager.StartCombat(_player, _enemies[_selectedEnemyIndex]);
        }

        private void SwitchEnemyAndStartCombat(int enemyIndex)
        {
            if (_player == null) return;

            _selectedEnemyIndex = Mathf.Clamp(enemyIndex, 0, _enemies.Count - 1);
            if (_player.SoulCharges <= 0)
            {
                _player.SoulCharges = _player.MaxSoulCharges;
                _player.CurrentHP = _player.MaxHP;
                _player.CurrentResource = _player.MaxResource;
            }
            else if (_player.CurrentHP <= 0)
            {
                _player.CurrentHP = Mathf.Max(1, _player.MaxHP / 3);
            }

            _activeTab = _player.Class == ClassType.Mage ? SubmenuTab.Spells : SubmenuTab.Skills;
            _combatManager.StartCombat(_player, _enemies[_selectedEnemyIndex]);
        }

        private void HandleCombatFinished(CombatState state)
        {
            RefreshCombatScreen();
        }

        private void RefreshCombatScreen()
        {
            if (_player == null || _combatManager.Enemy == null) return;
            CharacterStats enemy = _combatManager.Enemy;

            // Header & Enemy Switch Buttons
            string stateText = GetCombatStateLabel(_combatManager.State);
            string frozenText = _combatManager.ExtraPlayerTurnsRemaining > 0
                ? $" | TIEMPO DETENIDO (+{_combatManager.ExtraPlayerTurnsRemaining} turnos extra)"
                : string.Empty;
            _views.RoundHeaderText.text = $"Ronda {_combatManager.RoundNumber} · Turno {_combatManager.TurnNumber} · {stateText}{frozenText}";
            _views.TurnOrderText.text = _combatManager.TurnOrderPreview.Count > 0
                ? $"Orden VEL: {string.Join("  ->  ", _combatManager.TurnOrderPreview)}"
                : string.Empty;

            for (int i = 0; i < _views.CombatEnemySwitchButtons.Count; i++)
            {
                SetButtonHighlight(_views.CombatEnemySwitchButtons[i], i == _selectedEnemyIndex);
            }

            // Player Card
            _views.PlayerNameText.text = $"{_player.Name}  (Nv.{_player.Level} · {_player.RankName})";
            _views.PlayerMetaText.text = $"{IsthylCatalog.GetClassName(_player.Class)} | {IsthylCatalog.GetOriginName(_player.Origin)} | {_player.Passives.ActiveFormName} | Monedas: {_player.Coins} | EXP: {_player.Experience}/{CharacterStats.GetExpRequiredForNextLevel(_player.Level)}";
            _views.PlayerSoulChargesText.text = BuildSoulChargesString(_player.SoulCharges, _player.MaxSoulCharges);
            _views.PlayerSoulChargesText.color = _player.SoulCharges == 3
                ? new Color(0.45f, 0.95f, 0.55f)
                : (_player.SoulCharges == 2 ? new Color(0.95f, 0.78f, 0.25f) : new Color(0.95f, 0.35f, 0.35f));

            float playerHpRatio = Mathf.Clamp01((float)_player.CurrentHP / Mathf.Max(1, _player.MaxHP));
            _views.PlayerHpFill.anchorMax = new Vector2(playerHpRatio, 1f);
            string shieldNote = _player.ShieldHP > 0 ? $" (+{_player.ShieldHP} Escudo)" : string.Empty;
            _views.PlayerHpText.text = $"HP: {_player.CurrentHP} / {_player.MaxHP} ({playerHpRatio * 100f:0.#}%){shieldNote}";

            float playerResRatio = _player.MaxResource > 0 ? Mathf.Clamp01((float)_player.CurrentResource / _player.MaxResource) : 0f;
            _views.PlayerResFill.anchorMax = new Vector2(playerResRatio, 1f);
            _views.PlayerResText.text = $"{_player.ResourceLabel}: {_player.CurrentResource} / {_player.MaxResource}";

            _views.PlayerStatsText.text =
                $"F.Fís:{_player.GetEffectiveAttack(false)}  F.Mág:{_player.GetEffectiveAttack(true)}  Def.Fís:{_player.GetEffectiveDefense(false)}  Def.Mág:{_player.GetEffectiveDefense(true)}\n" +
                $"VEL:{_player.GetEffectiveSpeed()}  Crit:{_player.GetEffectiveCritChance() * 100f:0.#}% ({_player.CritDamageMultiplier:0.##}x)  Res(F/M/E): {_player.PhysicalResistance * 100f:0}%/{_player.GetEffectiveMagicResistance() * 100f:0}%/{_player.GetEffectiveElementalResistance() * 100f:0}%";

            _views.PlayerStatusesText.text = BuildStatusesSummary(_player);
            _views.PlayerBeastsText.text = _player.ReincarnationAbility == ReincarnationAbilityType.BeastDominion
                ? BuildTamedBeastsSummary(_player)
                : _player.Passives.Summary;

            // Enemy Card
            string catLabel = enemy.EnemyCategory == EnemyCategory.Humanoid
                ? "HUMANOIDE"
                : (enemy.EnemyCategory == EnemyCategory.BossBeast ? "BESTIA JEFE" : "BESTIA");
            _views.EnemyNameText.text = $"{enemy.Name}  (Nv.{enemy.Level} · {enemy.RankName})";
            _views.EnemyMetaText.text = $"[{catLabel}] · Estilo: {IsthylCatalog.GetClassName(enemy.Class)} · Recompensa: {enemy.CoinReward} mon. / {enemy.ExpReward} EXP";

            float enemyHpRatio = Mathf.Clamp01((float)enemy.CurrentHP / Mathf.Max(1, enemy.MaxHP));
            _views.EnemyHpFill.anchorMax = new Vector2(enemyHpRatio, 1f);
            bool capturableNow = _player.CanSubjugateBeast(enemy, out string captureHint);
            _views.EnemyHpFillImage.color = capturableNow ? ColEnemyHpCapturable : ColEnemyHpNormal;
            _views.EnemyHpText.text = $"HP: {enemy.CurrentHP} / {enemy.MaxHP} ({enemyHpRatio * 100f:0.0}%)";

            if (enemy.IsBeast)
            {
                _views.EnemyCaptureBadgeText.gameObject.SetActive(true);
                if (capturableNow)
                {
                    _views.EnemyCaptureBadgeText.text = "¡<= 5% HP! Lista para Subyugar en Habilidades";
                    _views.EnemyCaptureBadgeText.color = ColHighlightCapture;
                }
                else
                {
                    _views.EnemyCaptureBadgeText.text = _player.ReincarnationAbility == ReincarnationAbilityType.BeastDominion
                        ? $"Captura: {captureHint}"
                        : "Bestia (requiere Dominio de Bestias para capturar)";
                    _views.EnemyCaptureBadgeText.color = new Color(0.75f, 0.78f, 0.85f);
                }
            }
            else
            {
                _views.EnemyCaptureBadgeText.gameObject.SetActive(false);
            }

            _views.EnemyStatsText.text =
                $"F.Fís:{enemy.GetEffectiveAttack(false)}  F.Mág:{enemy.GetEffectiveAttack(true)}  Def.Fís:{enemy.GetEffectiveDefense(false)}  Def.Mág:{enemy.GetEffectiveDefense(true)}\n" +
                $"VEL:{enemy.GetEffectiveSpeed()}  Res(F/M/E): {enemy.PhysicalResistance * 100f:0}%/{enemy.GetEffectiveMagicResistance() * 100f:0}%/{enemy.GetEffectiveElementalResistance() * 100f:0}%";
            _views.EnemyStatusesText.text = BuildStatusesSummary(enemy);

            // Action Buttons
            bool canAct = _combatManager.State == CombatState.WaitingForPlayerInput;
            _views.AttackButton.interactable = canAct;
            _views.SkillsButton.interactable = canAct;
            _views.SpellsButton.interactable = canAct && _player.Class == ClassType.Mage;
            _views.SpellsButtonText.text = _player.Class == ClassType.Mage ? "Hechizos" : "Hechizos\n(Solo Mago)";
            _views.BackpackButton.interactable = canAct;
            _views.FleeButton.interactable = canAct;
            _views.FleeButtonText.text = $"Huir\n({_combatManager.GetCurrentFleeProbability() * 100f:0}%)";

            // Scrollable Log
            _views.LogText.text = string.Join("\n", _combatManager.CombatLog);
            Canvas.ForceUpdateCanvases();
            _views.LogScrollRect.verticalNormalizedPosition = 0f;

            RebuildSubmenu();
        }

        private void RebuildSubmenu()
        {
            ClearChildren(_views.SubmenuContent);
            if (_player == null) return;

            bool combatFinished = _combatManager.State == CombatState.Victory ||
                                  _combatManager.State == CombatState.CapturedBeast ||
                                  _combatManager.State == CombatState.Fled ||
                                  _combatManager.State == CombatState.Defeat;

            if (combatFinished && _activeTab != SubmenuTab.Shop)
            {
                BuildPostCombatSubmenu();
                return;
            }

            if (_activeTab == SubmenuTab.Shop)
            {
                BuildQuickShopSubmenu();
                return;
            }

            bool canAct = _combatManager.State == CombatState.WaitingForPlayerInput;

            switch (_activeTab)
            {
                case SubmenuTab.Skills:
                    _views.SubmenuTitleText.text = "Habilidades de Clase y Reencarnado";
                    BuildSkillsSubmenu(canAct);
                    break;

                case SubmenuTab.Spells:
                    _views.SubmenuTitleText.text = "Hechizos Elementales";
                    BuildSpellsSubmenu(canAct);
                    break;

                case SubmenuTab.Backpack:
                    _views.SubmenuTitleText.text = "Mochila (Objetos de Combate)";
                    BuildBackpackSubmenu(canAct);
                    break;
            }

            Canvas.ForceUpdateCanvases();
            _views.SubmenuScrollRect.verticalNormalizedPosition = 1f;
        }

        private void BuildSkillsSubmenu(bool canAct)
        {
            // Reincarnation Active Abilities first
            if (_player.ReincarnationAbility == ReincarnationAbilityType.TimeControl)
            {
                bool usable = canAct && _combatManager.CanUseTimeControl(out string reason);
                int cd = _player.GetCooldownRemaining(CombatManager.TimeControlSkillId);
                string label = cd > 0
                    ? $"Control del Tiempo — CD: {cd}t (+{_player.Passives.TimeControlExtraTurns} turnos extra)"
                    : $"Control del Tiempo (Activar: +{_player.Passives.TimeControlExtraTurns} turnos extra, CD 6)";
                AddSubmenuActionButton(label, _player.Passives.Summary, usable, false, () => _combatManager.ExecuteTimeControl());
            }
            else if (_player.ReincarnationAbility == ReincarnationAbilityType.BeastDominion)
            {
                string reason = "No es tu turno.";
                bool capturable = canAct && _player.CanSubjugateBeast(_combatManager.Enemy, out reason);
                string statusDesc = capturable
                    ? "¡OBJETIVO APTO! Pulsa para capturar esta bestia."
                    : reason;
                AddSubmenuActionButton("Subyugar Bestia (Dominio de Bestias)", statusDesc, capturable, capturable,
                    () => _combatManager.ExecuteBeastSubjugation());

                if (_player.TamedBeasts.Count > 0)
                {
                    int cd = _player.GetCooldownRemaining(CombatManager.BeastTameAssistId);
                    var beast = _player.TamedBeasts[_player.TamedBeasts.Count - 1];
                    string assistLabel = cd > 0
                        ? $"Ordenar Bestia: {beast.Name} (CD {cd}t)"
                        : $"Ordenar Bestia: {beast.Name} (Ataque aliado)";
                    AddSubmenuActionButton(assistLabel, "Tu bestia subyugada embiste al enemigo (CD 2t).", canAct && cd == 0, false,
                        () => _combatManager.ExecuteTamedBeastAssist());
                }
            }
            else
            {
                AddSubmenuInfoCard($"Pasiva: {_player.Passives.ActiveFormName}", _player.Passives.Summary);
            }

            // Warrior Aura skills
            if (_player.Class == ClassType.Warrior)
            {
                foreach (var skill in _player.KnownSkills)
                {
                    if (skill.Category != SkillCategory.WarriorSkill) continue;
                    SkillData captured = skill;
                    bool usable = canAct && _combatManager.CanUseSkill(captured, out string reason);
                    int cd = _player.GetCooldownRemaining(captured.Id);
                    int cost = _player.GetAdjustedResourceCost(captured);
                    string cdTag = cd > 0 ? $" | CD:{cd}t" : $" | CD:{_player.GetAdjustedCooldown(captured.CooldownTurns)}t";
                    AddSubmenuActionButton($"{captured.Name} ({cost} Aura{cdTag})", captured.Description, usable, false,
                        () => _combatManager.ExecutePlayerSkillOrSpell(captured));
                }
            }
            else
            {
                AddSubmenuInfoCard("Clase Mago", "Tus hechizos elementales están en la pestaña 'Hechizos'.");
            }
        }

        private void BuildSpellsSubmenu(bool canAct)
        {
            if (_player.Class != ClassType.Mage)
            {
                AddSubmenuInfoCard("Solo Mago", "El Guerrero sigue el Camino del Aura y no lanza hechizos.");
                return;
            }

            foreach (var spell in _player.KnownSkills)
            {
                if (spell.Category != SkillCategory.MageSpell) continue;
                SkillData captured = spell;
                bool usable = canAct && _combatManager.CanUseSkill(captured, out string reason);
                int cd = _player.GetCooldownRemaining(captured.Id);
                int cost = _player.GetAdjustedResourceCost(captured);
                string elemName = (captured.HasElement || captured.Category == SkillCategory.MageSpell)
                    ? IsthylCatalog.GetElementName(captured.Element)
                    : "Arcano";
                string cdTag = cd > 0 ? $"CD:{cd}t" : $"CD:{_player.GetAdjustedCooldown(captured.CooldownTurns)}t";
                AddSubmenuActionButton($"[{elemName}] {captured.Name} ({cost} MP | {cdTag})", captured.Description, usable, false,
                    () => _combatManager.ExecutePlayerSkillOrSpell(captured));
            }
        }

        private void BuildBackpackSubmenu(bool canAct)
        {
            foreach (var item in _player.Backpack)
            {
                ItemData captured = item;
                bool usable = canAct && captured.Quantity > 0;
                AddSubmenuActionButton($"{captured.Name} (x{captured.Quantity})", captured.Description, usable, false,
                    () => _combatManager.ExecutePlayerItem(captured));
            }
        }

        private void BuildPostCombatSubmenu()
        {
            switch (_combatManager.State)
            {
                case CombatState.Victory:
                    _views.SubmenuTitleText.text = "¡COMBATE GANADO!";
                    break;
                case CombatState.CapturedBeast:
                    _views.SubmenuTitleText.text = $"¡BESTIA CAPTURADA: {_combatManager.LastCapturedBeast?.Name}!";
                    break;
                case CombatState.Fled:
                    _views.SubmenuTitleText.text = "Has huido del combate";
                    break;
                case CombatState.Defeat:
                    _views.SubmenuTitleText.text = "MUERTE DEFINITIVA (0/3 Cargas del Alma)";
                    break;
            }

            if (_combatManager.State != CombatState.Defeat)
            {
                AddSubmenuActionButton("Siguiente Combate (Descansar HP/Recurso al 100%)",
                    "Recupera toda tu vida y recurso y enfrenta al enemigo seleccionado.", true, true, () =>
                    {
                        _player.CurrentHP = _player.MaxHP;
                        _player.CurrentResource = _player.MaxResource;
                        SwitchEnemyAndStartCombat(_selectedEnemyIndex);
                    });

                int nextIdx = (_selectedEnemyIndex + 1) % _enemies.Count;
                AddSubmenuActionButton($"Enfrentar a {_enemies[nextIdx].Name} (Sin curar)",
                    "Continúa con tu HP, Maná/Aura y Cargas del Alma actuales.", true, false, () =>
                    {
                        SwitchEnemyAndStartCombat(nextIdx);
                    });

                string discountInfo = _player.ShopDiscount > 0f ? " (10% dto. Mercader activo)" : string.Empty;
                AddSubmenuActionButton($"Tienda Rápida de Mochila{discountInfo}",
                    $"Monedas disponibles: {_player.Coins}. Compra pociones y bombas de humo.", true, false, () =>
                    {
                        _activeTab = SubmenuTab.Shop;
                        RebuildSubmenu();
                    });
            }

            AddSubmenuActionButton("Volver a Creación de Personaje",
                "Crea un nuevo reencarnado para probar otra clase, origen o habilidad.", true, false, ShowCreationScreen);
        }

        private void BuildQuickShopSubmenu()
        {
            _views.SubmenuTitleText.text = $"Tienda Rápida — Monedas: {_player.Coins}" +
                                          (_player.ShopDiscount > 0f ? " (Dto. Mercader -10%)" : string.Empty);

            foreach (var item in _player.Backpack)
            {
                ItemData captured = item;
                int finalPrice = Mathf.Max(1, Mathf.RoundToInt(captured.Price * (1f - _player.ShopDiscount)));
                bool canBuy = _player.Coins >= finalPrice;
                AddSubmenuActionButton($"Comprar {captured.Name} — {finalPrice} mon. (Tienes: x{captured.Quantity})",
                    captured.Description, canBuy, false, () =>
                    {
                        if (_player.Coins >= finalPrice)
                        {
                            _player.Coins -= finalPrice;
                            captured.Quantity++;
                            RefreshCombatScreen();
                        }
                    });
            }

            AddSubmenuActionButton("Cerrar Tienda", "Regresa a las opciones de combate.", true, true, () =>
            {
                _activeTab = SubmenuTab.Skills;
                RebuildSubmenu();
            });
        }

        private void AddSubmenuActionButton(string title, string subtitle, bool interactable, bool highlight, Action onClick)
        {
            GameObject go = new GameObject("SubmenuBtn", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(_views.SubmenuContent, false);

            var layout = go.GetComponent<LayoutElement>();
            layout.minHeight = 52;
            layout.preferredHeight = 52;

            var img = go.GetComponent<Image>();
            img.sprite = _views.WhiteSprite;
            img.color = !interactable ? ColDisabled : (highlight ? new Color(0.20f, 0.56f, 0.34f, 1f) : new Color(0.20f, 0.25f, 0.34f, 1f));

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.interactable = interactable;
            btn.onClick.AddListener(() => onClick?.Invoke());

            GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(go.transform, false);
            var labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(10, 4);
            labelRect.offsetMax = new Vector2(-10, -4);

            var txt = labelGo.GetComponent<Text>();
            txt.font = _views.DefaultFont;
            txt.fontSize = 13;
            txt.supportRichText = true;
            txt.raycastTarget = false;
            txt.color = interactable ? Color.white : new Color(0.65f, 0.65f, 0.70f, 1f);
            txt.alignment = TextAnchor.MiddleLeft;
            txt.text = $"<b>{title}</b>\n<size=11>{subtitle}</size>";
        }

        private void AddSubmenuInfoCard(string title, string body)
        {
            GameObject go = new GameObject("SubmenuInfo", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            go.transform.SetParent(_views.SubmenuContent, false);

            var layout = go.GetComponent<LayoutElement>();
            layout.minHeight = 46;
            layout.preferredHeight = 46;

            var img = go.GetComponent<Image>();
            img.sprite = _views.WhiteSprite;
            img.color = new Color(0.14f, 0.16f, 0.21f, 0.9f);

            GameObject labelGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(go.transform, false);
            var rect = labelGo.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(10, 4);
            rect.offsetMax = new Vector2(-10, -4);

            var txt = labelGo.GetComponent<Text>();
            txt.font = _views.DefaultFont;
            txt.fontSize = 12;
            txt.supportRichText = true;
            txt.raycastTarget = false;
            txt.color = new Color(0.84f, 0.87f, 0.92f, 1f);
            txt.alignment = TextAnchor.MiddleLeft;
            txt.text = $"<b>{title}</b>: {body}";
        }

        private static string BuildSoulChargesString(int current, int max)
        {
            var sb = new StringBuilder("Cargas del Alma (Vidas): ");
            for (int i = 0; i < max; i++)
            {
                sb.Append(i < current ? "[●] " : "[○] ");
            }
            sb.Append($"({current}/{max})");
            return sb.ToString();
        }

        private static string BuildStatusesSummary(CharacterStats target)
        {
            var parts = new List<string>();
            foreach (var st in target.ActiveStatuses)
            {
                parts.Add($"{StatusEffectInstance.GetDisplayName(st.Type)} ({st.RemainingTurns}t)");
            }
            if (target.TempPhysicalDefenseBoostTurns > 0) parts.Add($"+{target.TempPhysicalDefenseBoostPercent * 100f:0}% Def.Fís ({target.TempPhysicalDefenseBoostTurns}t)");
            if (target.TempMagicResistanceBoostTurns > 0) parts.Add($"+{target.TempMagicResistanceBoostPercent * 100f:0}% Res.Mág ({target.TempMagicResistanceBoostTurns}t)");
            if (target.TempSpeedModifierTurns > 0) parts.Add($"{target.TempSpeedModifierPercent * 100f:+0;-0}% VEL ({target.TempSpeedModifierTurns}t)");
            if (target.DodgeNextBasicAttack) parts.Add("Esquiva Básico");
            if (target.ElementalResistanceDebuffPercent > 0f) parts.Add($"-{target.ElementalResistanceDebuffPercent * 100f:0}% Res.Elem");

            return parts.Count > 0 ? "Estados: " + string.Join(" | ", parts) : "Estados: Ninguno";
        }

        private static string BuildTamedBeastsSummary(CharacterStats player)
        {
            if (player.TamedBeasts.Count == 0)
            {
                return $"Bestias domadas: 0 (Máx: {player.Passives.MaxNormalBeasts} normal o {player.Passives.MaxBossBeasts} jefe)";
            }

            var names = new List<string>();
            foreach (var b in player.TamedBeasts)
            {
                names.Add($"{b.Name} Nv.{b.Level}" + (b.IsBoss ? " [Jefe]" : ""));
            }
            return $"Bestias domadas: {string.Join(", ", names)}";
        }

        private static string GetCombatStateLabel(CombatState state)
        {
            switch (state)
            {
                case CombatState.WaitingForPlayerInput: return "Tu Turno";
                case CombatState.ExecutingEnemyTurn: return "Turno Enemigo";
                case CombatState.Victory: return "Victoria";
                case CombatState.CapturedBeast: return "Bestia Capturada";
                case CombatState.Fled: return "Huida";
                case CombatState.Defeat: return "Derrota";
                default: return "Preparando";
            }
        }

        private static void SetButtonHighlight(Button btn, bool selected)
        {
            if (btn != null && btn.targetGraphic is Image img)
            {
                img.color = selected ? ColSelected : ColUnselected;
            }
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Destroy(parent.GetChild(i).gameObject);
            }
        }
    }
}
