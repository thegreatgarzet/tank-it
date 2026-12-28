using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Arena.UI
{
    /// <summary>Só mostra a tela e avisa sobre cliques. Não conhece o Fusion.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class RoomView : MonoBehaviour
    {
        public event Action CreateClicked;
        public event Action<string> JoinClicked;
        public event Action LeaveClicked;

        private VisualElement _menu;
        private VisualElement _room;
        private TextField _codeField;
        private Button _createButton;
        private Button _joinButton;
        private Label _message;
        private Label _roomCode;
        private Label _roomPlayers;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _menu = root.Q("menu");
            _room = root.Q("room");
            _codeField = root.Q<TextField>("code");
            _createButton = root.Q<Button>("create");
            _joinButton = root.Q<Button>("join");
            _message = root.Q<Label>("message");
            _roomCode = root.Q<Label>("room-code");
            _roomPlayers = root.Q<Label>("room-players");

            _createButton.clicked += () => CreateClicked?.Invoke();
            _joinButton.clicked += () => JoinClicked?.Invoke(_codeField.value);
            root.Q<Button>("leave").clicked += () => LeaveClicked?.Invoke();

            ShowMenu(string.Empty);
        }

        public void ShowMenu(string message)
        {
            SetVisible(_menu, true);
            SetVisible(_room, false);
            SetBusy(false, message);
        }

        public void ShowBusy(string message) => SetBusy(true, message);

        public void ShowRoom(string code)
        {
            SetVisible(_menu, false);
            SetVisible(_room, true);
            _roomCode.text = code;
        }

        /// <summary>Deixa o código pronto no campo, para voltar à sala com um clique.</summary>
        public void SetCode(string code) => _codeField.value = code;

        public void SetPlayerCount(int count, int max) => _roomPlayers.text = $"{count}/{max} jogadores";

        private void SetBusy(bool busy, string message)
        {
            _createButton.SetEnabled(!busy);
            _joinButton.SetEnabled(!busy);
            _codeField.SetEnabled(!busy);
            _message.text = message;
        }

        private static void SetVisible(VisualElement element, bool visible)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
