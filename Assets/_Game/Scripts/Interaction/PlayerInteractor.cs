
using UnityEngine;
using UnityEngine.InputSystem;

namespace CaseClosed
{
    public class PlayerInteractor : MonoBehaviour
    {
        // Serialized dependencies
        [SerializeField] private Camera interactionCamera;
        [SerializeField] private InputActionAsset inputActionAssetGameplay;

        // Runtime references
        private InputActionMap gameplayMap;
        private InputAction pointAction;
        private InputAction interactAction;
        private InputAction scrollAction;

        private bool isInitialized;

        private void Awake()
        {
            // Validate the Camera reference
            if (interactionCamera == null)
            {
                Debug.LogError(
                    "PlayerInteractor: Interaction Camera is not assigned.",
                    this
                );

                enabled = false;
                return;
            }

            // Validate the Input Action Asset reference
            if (inputActionAssetGameplay == null)
            {
                Debug.LogError(
                    "PlayerInteractor: Input Action Asset is not assigned.",
                    this
                );

                enabled = false;
                return;
            }

            // Retrieve the Gameplay Action Map
            gameplayMap = inputActionAssetGameplay.FindActionMap(
                "Gameplay", false
            );

            // Validate the Action Map
            if (gameplayMap == null)
            {
                Debug.LogError(
                    "PlayerInteractor: Gameplay Action Map not found.",
                    this
                );

                enabled = false;
                return;
            }

            // Retrieve individual Input Actions
            pointAction = gameplayMap.FindAction("Point");
            interactAction = gameplayMap.FindAction("Interact");
            scrollAction = gameplayMap.FindAction("Scroll");

            // Validate the Input Actions
            if (pointAction == null ||
                interactAction == null ||
                scrollAction == null)
            {
                Debug.LogError(
                    "PlayerInteractor: One or more required Input Actions are missing.",
                    this
                );

                enabled = false;
                return;
            }

            isInitialized = true;

            Debug.Log("PlayerInteractor initialized successfully.", this);
        }


        private void OnEnable()
        {
            // Enable input only after successful initialization
            if (isInitialized)
            {
                interactAction.performed += OnInteractPerformed;
                gameplayMap.Enable();
            }
        }


        private void Update()
        {
            if (!isInitialized)
            {
                return;
            }

            float verticalScroll = scrollAction.ReadValue<Vector2>().y;
            if (verticalScroll != 0)
            {
                Debug.Log($"Vertical Scroll Amount: {verticalScroll}");
            }
        }


        private void OnDisable()
        {
            // Disable input if initialization succeeded
            if (isInitialized)
            {
                interactAction.performed -= OnInteractPerformed;
                gameplayMap.Disable();
            }
        }


        private void OnInteractPerformed(
            InputAction.CallbackContext context)
        {
            Vector2 pointerPosition = pointAction.ReadValue<Vector2>();

            Debug.Log($"Current Pointer Position: {pointerPosition}");
        }

    }
}
