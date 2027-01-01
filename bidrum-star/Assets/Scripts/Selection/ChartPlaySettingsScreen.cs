using System;
using System.Collections.Generic;
using System.Globalization;
using BidrumStar.Playing;
using TMPro;
using UnityEngine;

namespace BidrumStar.Selection
{
    /// <summary>
    /// Lets the player change <see cref="GameContext.ChartPlaySettings"/>: select a setting, and then how to change it.
    /// Both lists are circular. It covers the whole parent while it's open. Keep it inactive in the scene.
    /// </summary>
    public class ChartPlaySettingsScreen : MonoBehaviour
    {
        private enum Item
        {
            Back,
            Speed,
            Bpm,
            Rush,
            BgaDark,
        }

        /// <summary>A choice of the list below the settings.</summary>
        private readonly struct Option
        {
            public string Label { get; }
            public Action Apply { get; }

            public Option(string label, Action apply)
            {
                Label = label;
                Apply = apply;
            }
        }

        private static readonly Item[] Items = (Item[])Enum.GetValues(typeof(Item));
        private static readonly double[] SpeedSteps = { -1, -0.1, 0.1, 1 };
        private static readonly int[] BpmSteps = { -100, -10, -1, 1, 10, 100 };
        private static readonly double[] RushSteps = { -0.1, 0.1 };

        [Header("Prefabs")]
        [SerializeField] private SettingCard cardPrefab;
        [SerializeField] private LevelBadge optionPrefab;

        [Header("Objects")]
        [SerializeField] private RectTransform itemList;
        [SerializeField] private RectTransform optionList;
        [SerializeField] private TMP_Text header;
        [SerializeField] private TMP_Text description;

        [Tooltip("Opacity of the other settings while changing one")]
        [SerializeField, Range(0, 1)] private float otherItemOpacity = 0.3f;

        private readonly List<SettingCard> _cards = new();
        private readonly List<LevelBadge> _optionBadges = new();
        private readonly List<Option> _options = new();
        private Item _item;
        private int _optionIndex;
        private bool _isSelectingOption;

        public bool IsOpen => gameObject.activeSelf;

        private static ChartPlaySettings Settings => GameContext.ChartPlaySettings;

        private void Awake()
        {
            header.text = Texts.Get("settings.header");
            foreach (var _ in Items)
            {
                _cards.Add(Instantiate(cardPrefab, itemList));
            }
        }

        public void Open()
        {
            gameObject.SetActive(true);
            _item = Item.Speed;
            _isSelectingOption = false;
            Render();
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Call this while it's open. It's closed when the player goes back.</summary>
        public void Process(SongSelectionCommand command)
        {
            switch (command)
            {
                case SongSelectionCommand.Left:
                    Move(-1);
                    break;
                case SongSelectionCommand.Right:
                    Move(1);
                    break;
                case SongSelectionCommand.Confirm:
                    Confirm();
                    break;
                default:
                    return;
            }

            Render();
        }

        private void Move(int direction)
        {
            if (_isSelectingOption)
            {
                _optionIndex = (_optionIndex + direction + _options.Count) % _options.Count;
            }
            else
            {
                _item = Items[((int)_item + direction + Items.Length) % Items.Length];
            }
        }

        private void Confirm()
        {
            if (_isSelectingOption)
            {
                _options[_optionIndex].Apply();
                return;
            }

            switch (_item)
            {
                case Item.Back:
                    Close();
                    break;
                case Item.BgaDark:
                    Settings.IsBgaDark = !Settings.IsBgaDark; // There are only two values
                    break;
                default:
                    _isSelectingOption = true;
                    UpdateOptions();
                    break;
            }
        }

        private void UpdateOptions()
        {
            _options.Clear();
            _options.Add(new Option(Texts.Get("level.back"), () => _isSelectingOption = false));
            switch (_item)
            {
                case Item.Speed when Settings.Speed == null:
                    AddTurnOn(() => Settings.SetSpeed(ChartPlaySettings.DefaultSpeed));
                    break;
                case Item.Speed:
                    foreach (var step in SpeedSteps)
                    {
                        AddOption(Format(step, "+0.0;-0.0"), () => Settings.SetSpeed(Settings.Speed.Value + step));
                    }

                    break;
                case Item.Bpm when Settings.Bpm == null:
                    AddTurnOn(() => Settings.SetBpm(ChartPlaySettings.DefaultBpm));
                    break;
                case Item.Bpm:
                    foreach (var step in BpmSteps)
                    {
                        AddOption(Format(step, "+0;-0"), () => Settings.SetBpm(Settings.Bpm.Value + step));
                    }

                    break;
                case Item.Rush:
                    foreach (var step in RushSteps)
                    {
                        AddOption(Format(step, "+0.0;-0.0"), () => Settings.SetRush(Settings.Rush + step));
                    }

                    break;
            }

            _optionIndex = (_options.Count + 1) / 2; // The smallest increase, or turning it on
        }

        private void AddOption(string label, Action apply)
        {
            _options.Add(new Option(label, apply));
        }

        private void AddTurnOn(Action apply)
        {
            AddOption(Texts.Get("settings.turn-on"), () =>
            {
                apply();
                UpdateOptions(); // Now the value can be changed
            });
        }

        private void Render()
        {
            foreach (var item in Items)
            {
                var (title, value) = GetTexts(item);
                var opacity = _isSelectingOption && item != _item ? otherItemOpacity : 1;
                _cards[(int)item].Render(title, value, item == _item, opacity);
            }

            description.text = _item switch
            {
                Item.Speed => Texts.Get("settings.speed.description"),
                Item.Bpm => Texts.Get("settings.bpm.description"),
                Item.Rush => Texts.Get("settings.rush.description"),
                Item.BgaDark => Texts.Get("settings.bga-dark.description"),
                _ => "",
            };
            RenderOptions();
        }

        private void RenderOptions()
        {
            optionList.gameObject.SetActive(_isSelectingOption);
            if (!_isSelectingOption)
            {
                return;
            }

            while (_optionBadges.Count < _options.Count)
            {
                _optionBadges.Add(Instantiate(optionPrefab, optionList));
            }

            for (var i = 0; i < _optionBadges.Count; i++)
            {
                _optionBadges[i].gameObject.SetActive(i < _options.Count);
                if (i < _options.Count)
                {
                    _optionBadges[i].RenderText(_options[i].Label, i == _optionIndex);
                }
            }
        }

        private static (string Title, string Value) GetTexts(Item item)
        {
            var off = Texts.Get("settings.off");
            return item switch
            {
                Item.Back => (Texts.Get("level.back"), null),
                Item.Speed => (Texts.Get("settings.speed"), Settings.Speed is { } speed ? Format(speed, "x0.0") : off),
                Item.Bpm => (Texts.Get("settings.bpm"), Settings.Bpm is { } bpm ? Format(bpm, "0") : off),
                Item.Rush => (Texts.Get("settings.rush"), Format(Settings.Rush, "x0.0")),
                Item.BgaDark => (Texts.Get("settings.bga-dark"), Settings.IsBgaDark ? Texts.Get("settings.on") : off),
                _ => throw new ArgumentOutOfRangeException(nameof(item), item, null),
            };
        }

        private static string Format(double value, string format)
        {
            return value.ToString(format, CultureInfo.InvariantCulture);
        }
    }
}
