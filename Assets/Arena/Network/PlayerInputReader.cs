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

        private void Awake() => GetComponent<NetworkEvents>().OnInput.AddListener(HandleInput);

        private void OnEnable() => _moveAction.action.Enable();

        private void OnDisable() => _moveAction.action.Disable();

        /// <summary>O Fusion chama uma vez por tick, só para o jogador local.</summary>
        private void HandleInput(NetworkRunner runner, NetworkInput input)
        {
            // TODO 2: são três linhas, uma por passo. Aqui ninguém se move: só anotamos o que o jogador quer.
            //
            // Passo 1 - LER: guarde em um Vector2 a direção apertada agora.
            //   _moveAction.action é a ação do Input System. Ela tem o método ReadValue<T>(); aqui, T é Vector2.
            //   Exemplo do valor: D apertado = (1, 0); W apertado = (0, 1); nada apertado = (0, 0).
            //
            Vector2 currentInput = _moveAction.action.ReadValue<Vector2>();
            // Passo 2 - MONTAR: crie um PlayerInputData e coloque a direção no campo Move.
            //
            PlayerInputData newInputData = new PlayerInputData();
            newInputData.Move = currentInput;
            // Passo 3 - ENTREGAR: passe esse PlayerInputData para input.Set(...).
            //   "input" é o parâmetro deste método: um envelope vazio que o Fusion leva até o host.
            //   Sem o Set, o envelope vai vazio e o personagem não anda.
            input.Set(newInputData);
        }
    }
}
