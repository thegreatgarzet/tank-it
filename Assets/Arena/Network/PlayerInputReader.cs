using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Arena.Network
{
    /// <summary>Fica no prefab do NetworkRunner. Lê o controle deste computador e entrega ao Fusion.</summary>
    [RequireComponent(typeof(NetworkEvents))]
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _fireAction;

        private void Awake() => GetComponent<NetworkEvents>().OnInput.AddListener(HandleInput);

        private void OnEnable()
        {
            _moveAction.action.Enable();
            _fireAction.action.Enable();
        }

        private void OnDisable()
        {
            _moveAction.action.Disable();
            _fireAction.action.Disable();
        }

        /// <summary>O Fusion chama uma vez por tick, só para o jogador local.</summary>
        private void HandleInput(NetworkRunner runner, NetworkInput input)
        {
            Vector2 currentInput = _moveAction.action.ReadValue<Vector2>();
            Vector2 aimDirection = ReadAim(runner);
            bool fired = _fireAction.action.IsPressed();

            PlayerInputData newInputData = new PlayerInputData();
            newInputData.Move = currentInput;
            newInputData.Fire = fired;
            newInputData.Aim = aimDirection;
            // TODO 3: preencha também Aim e Fire, antes do Set.
            //  - Aim: o método ReadAim, logo abaixo, já devolve a direção do personagem até o mouse.
            //  - Fire: _fireAction.action tem o método IsPressed(), que devolve um bool.

            input.Set(newInputData);
        }

        /// <summary>Direção do personagem local até o mouse.</summary>
        private static Vector2 ReadAim(NetworkRunner runner)
        {
            if (Mouse.current == null || !runner.TryGetPlayerObject(runner.LocalPlayer, out NetworkObject player))
            {
                return Vector2.zero;
            }

            Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            return (mouse - (Vector2)player.transform.position).normalized;
        }
    }
}
