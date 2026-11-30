using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrailboundMenu
{
  
    public class MainMenuController : MonoBehaviour
    {
        [Header("Buttons")]
        public Button continueButton;
        public Button newGameButton;
        public Button optionsButton;
        public Button quitButton;

        [Header("Visuals")]
        public RectTransform selector;
        public Text hintText;
        public GameObject saveInfoRoot;
        public GameObject noSaveRoot;
        [Tooltip("Creatures that bob up and down by one pixel.")]
        public RectTransform[] bobbers;

        [Header("Save data")]
        [Tooltip("Hook this to your real save system. When false, CONTINUE is greyed out.")]
        public bool hasSave = true;

        [Header("Player info panel (top-left)")]
        public Text nameText;
        public Text badgesText;
        public Text timeText;
        public Text dexCountText;
        public RectTransform dexBarFill;
        [Tooltip("Up to 6 characters. Letters, digits, space and - ' . only (the pixel font has no other glyphs).")]
        public string playerName = "Group5";
        public int badges = 3;
        public int badgeTotal = 8;
        public int dexSeen = 24;
        public int dexTotal = 150;
        [Tooltip("On: TIME shows the computer's current clock. Off: TIME text is left as it is.")]
        public bool useRealClock = true;

        [Header("Scene to load")]
        public string gameSceneName = "Game";

        [Header("Optional: add your own logic here")]
        public UnityEvent onContinue = new UnityEvent();
        public UnityEvent onNewGame = new UnityEvent();
        public UnityEvent onOptions = new UnityEvent();

        static readonly string[] Hints =
        {
            "CONTINUE YOUR\nADVENTURE?",
            "START A NEW\nADVENTURE?",
            "CHANGE SOUND AND\nCONTROLS?",
            "LEAVE THE GAME?"
        };

        const string NoSaveHint = "NO SAVE DATA\nFOUND.";
        const string NameKey = "trailbound_player_name";
        const int MaxNameLength = 6;
        const float DexBarInnerWidth = 78f;

        int _clockKey = -1;

        Button[] _buttons;
        GameObject _lastSelected;
        int _shownIndex = -1;
        bool _appliedHasSave;
        Vector2[] _bobBase;

        void Awake()
        {
            _buttons = new Button[] { continueButton, newGameButton, optionsButton, quitButton };
            if (PlayerPrefs.HasKey(NameKey)) playerName = PlayerPrefs.GetString(NameKey);
        }

        void Start()
        {
            if (continueButton != null) continueButton.onClick.AddListener(OnContinue);
            if (newGameButton != null) newGameButton.onClick.AddListener(OnNewGame);
            if (optionsButton != null) optionsButton.onClick.AddListener(OnOptions);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuit);

            if (bobbers != null)
            {
                _bobBase = new Vector2[bobbers.Length];
                for (int i = 0; i < bobbers.Length; i++)
                {
                    if (bobbers[i] != null) _bobBase[i] = bobbers[i].anchoredPosition;
                }
            }

            ApplySaveState();
            RefreshInfo();
            UpdateClock();

            EventSystem es = EventSystem.current;
            if (es != null)
            {
                GameObject first = FirstUsable();
                if (first != null) es.SetSelectedGameObject(first);
            }
        }

        void Update()
        {
            if (_appliedHasSave != hasSave) ApplySaveState();

            EventSystem es = EventSystem.current;
            if (es != null)
            {
                GameObject cur = es.currentSelectedGameObject;
                if (cur == null || IndexOf(cur) < 0)
                {
                    GameObject restore = (_lastSelected != null && IsUsable(_lastSelected)) ? _lastSelected : FirstUsable();
                    if (restore != null)
                    {
                        es.SetSelectedGameObject(restore);
                        cur = restore;
                    }
                }

                int idx = IndexOf(cur);
                if (idx >= 0)
                {
                    _lastSelected = cur;
                    if (idx != _shownIndex) ShowSelection(idx);
                }
            }

            AnimateBobbers();
            UpdateClock();
        }

        void OnValidate()
        {
            if (Application.isPlaying) RefreshInfo();
        }

        public void SetPlayerName(string newName)
        {
            playerName = CleanName(newName);
            PlayerPrefs.SetString(NameKey, playerName);
            PlayerPrefs.Save();
            RefreshInfo();
        }

        public void RefreshInfo()
        {
            if (nameText != null) nameText.text = CleanName(playerName);
            if (badgesText != null) badgesText.text = "BADGES " + badges + "/" + badgeTotal;
            if (dexCountText != null) dexCountText.text = dexSeen.ToString("000") + "/" + dexTotal.ToString("000");
            if (dexBarFill != null)
            {
                float t = dexTotal > 0 ? Mathf.Clamp01((float)dexSeen / dexTotal) : 0f;
                dexBarFill.sizeDelta = new Vector2(Mathf.Round(DexBarInnerWidth * t), dexBarFill.sizeDelta.y);
            }
        }

        void UpdateClock()
        {
            if (!useRealClock || timeText == null) return;
            System.DateTime now = System.DateTime.Now;
            int key = now.Hour * 60 + now.Minute;
            if (key == _clockKey) return;
            _clockKey = key;
            timeText.text = "TIME " + now.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
        }

        static string CleanName(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "PLAYER";
            const string allowed = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 -'.";
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            string upper = raw.ToUpperInvariant();
            for (int i = 0; i < upper.Length && sb.Length < MaxNameLength; i++)
            {
                if (allowed.IndexOf(upper[i]) >= 0) sb.Append(upper[i]);
            }
            string s = sb.ToString().Trim();
            return s.Length > 0 ? s : "PLAYER";
        }

      
        void ApplySaveState()
        {
            _appliedHasSave = hasSave;
            if (continueButton != null) continueButton.interactable = hasSave;
            if (saveInfoRoot != null) saveInfoRoot.SetActive(hasSave);
            if (noSaveRoot != null) noSaveRoot.SetActive(!hasSave);
            _shownIndex = -1; 
        }

        int IndexOf(GameObject go)
        {
            if (go == null || _buttons == null) return -1;
            for (int i = 0; i < _buttons.Length; i++)
            {
                if (_buttons[i] != null && _buttons[i].gameObject == go) return i;
            }
            return -1;
        }

        bool IsUsable(GameObject go)
        {
            Button b = go.GetComponent<Button>();
            return b != null && b.interactable && b.gameObject.activeInHierarchy;
        }

        GameObject FirstUsable()
        {
            for (int i = 0; i < _buttons.Length; i++)
            {
                if (_buttons[i] != null && _buttons[i].interactable) return _buttons[i].gameObject;
            }
            return null;
        }

        void ShowSelection(int idx)
        {
            _shownIndex = idx;

            if (hintText != null)
            {
                hintText.text = (idx == 0 && !hasSave) ? NoSaveHint : Hints[idx];
            }

            if (selector != null)
            {
                RectTransform target = (RectTransform)_buttons[idx].transform;
                const float pad = 4f;
                selector.anchorMin = target.anchorMin;
                selector.anchorMax = target.anchorMax;
                selector.pivot = target.pivot;
                selector.sizeDelta = target.sizeDelta + new Vector2(pad * 2f, pad * 2f);
                selector.anchoredPosition = target.anchoredPosition +
                    new Vector2(-pad + pad * 2f * target.pivot.x, -pad + pad * 2f * target.pivot.y);
                selector.gameObject.SetActive(true);
            }
        }

        void AnimateBobbers()
        {
            if (bobbers == null || _bobBase == null) return;
            for (int i = 0; i < bobbers.Length; i++)
            {
                if (bobbers[i] == null) continue;
                int step = (Mathf.FloorToInt(Time.unscaledTime * 1.5f) + i) & 1; 
                bobbers[i].anchoredPosition = _bobBase[i] + new Vector2(0f, step);
            }
        }


        void OnContinue()
        {
            if (onContinue.GetPersistentEventCount() > 0) onContinue.Invoke();
            else LoadGame();
        }

        void OnNewGame()
        {
            if (onNewGame.GetPersistentEventCount() > 0) onNewGame.Invoke();
            else LoadGame();
        }

        void OnOptions()
        {
            if (onOptions.GetPersistentEventCount() > 0) onOptions.Invoke();
            else Debug.Log("[Trailbound] OPTIONS pressed. Hook up your options screen through the 'On Options' event.");
        }

        void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void LoadGame()
        {
            if (Application.CanStreamedLevelBeLoaded(gameSceneName))
            {
                SceneManager.LoadScene(gameSceneName);
            }
            else
            {
                Debug.Log("[Trailbound] Scene '" + gameSceneName +
                          "' is not in Build Settings yet. Add your game scene and set 'Game Scene Name' on MainMenuController.");
            }
        }
    }
}
