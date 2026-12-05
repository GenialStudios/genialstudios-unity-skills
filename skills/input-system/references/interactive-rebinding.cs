using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GenialStudios.Input
{
    public class InputRebindService : MonoBehaviour
    {
        public const string OverridesPlayerPrefsKey = "InputBindingOverrides";

        InputActionAsset _inputActionAsset;
        InputActionRebindingExtensions.RebindingOperation _rebindingOperation;

        public event Action OnRebindCompleted;
        public event Action OnRebindCanceled;

        public void Initialize(InputActionAsset inputActionAsset)
        {
            _inputActionAsset = inputActionAsset;
            LoadOverrides();
        }

        public void StartInteractiveRebind(InputAction targetAction, int bindingIndex)
        {
            if (targetAction == null) return;

            targetAction.Disable();

            _rebindingOperation?.Dispose();
            _rebindingOperation = targetAction
                .PerformInteractiveRebinding(bindingIndex)
                .WithControlsExcluding("Mouse")
                .OnMatchWaitForAnother(0.1f)
                .OnComplete(operation => CompleteRebind(targetAction))
                .OnCancel(operation => CancelRebind(targetAction))
                .Start();
        }

        public void SaveOverrides()
        {
            string overridesJson = _inputActionAsset.SaveBindingOverridesAsJson();
            PlayerPrefs.SetString(OverridesPlayerPrefsKey, overridesJson);
            PlayerPrefs.Save();
        }

        public void LoadOverrides()
        {
            if (!PlayerPrefs.HasKey(OverridesPlayerPrefsKey)) return;

            string overridesJson = PlayerPrefs.GetString(OverridesPlayerPrefsKey);
            _inputActionAsset.LoadBindingOverridesFromJson(overridesJson);
        }

        void OnDisable() => _rebindingOperation?.Dispose();

        void CompleteRebind(InputAction targetAction)
        {
            _rebindingOperation?.Dispose();
            _rebindingOperation = null;
            targetAction.Enable();
            SaveOverrides();
            OnRebindCompleted?.Invoke();
        }

        void CancelRebind(InputAction targetAction)
        {
            _rebindingOperation?.Dispose();
            _rebindingOperation = null;
            targetAction.Enable();
            OnRebindCanceled?.Invoke();
        }
    }
}

