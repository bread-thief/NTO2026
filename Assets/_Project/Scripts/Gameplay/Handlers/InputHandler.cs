using System;
using UnityEngine;
using _Project.Scripts.Gameplay.Readers;

namespace _Project.Scripts.Gameplay.Handlers
{
    public class InputHandler : MonoBehaviour
    {
        [SerializeField] private InputReader _reader;

        public event Action<Vector2> OnPrimaryPressed;
        public event Action<Vector2> OnPrimaryReleased;
        public event Action<Vector2> OnSecondaryPressed;
        public event Action<Vector2> OnSecondaryReleased;
        public event Action<Vector2> OnMiddlePressed;
        public event Action<Vector2> OnMiddleReleased;

        private Vector2 _pointerScreenPosition;

        public Vector2 PointerScreenPosition => _pointerScreenPosition;

        private void Awake()
        {
            if (_reader == null)
            {
                _reader = ScriptableObject.CreateInstance<InputReader>();
            }
        }

        private void OnEnable()
        {
            if (_reader != null)
            {
                _reader.PositionAction += HandlePosition;
                _reader.PrimaryPressed += HandlePrimary;
                _reader.PrimaryReleased += HandlePrimaryRelease;
                _reader.SecondaryPressed += HandleSecondary;
                _reader.SecondaryReleased += HandleSecondaryRelease;
                _reader.MiddlePressed += HandleMiddle;
                _reader.MiddleReleased += HandleMiddleRelease;
            }
        }

        private void OnDisable()
        {
            if (_reader != null)
            {
                _reader.PositionAction -= HandlePosition;
                _reader.PrimaryPressed -= HandlePrimary;
                _reader.PrimaryReleased -= HandlePrimaryRelease;
                _reader.SecondaryPressed -= HandleSecondary;
                _reader.SecondaryReleased -= HandleSecondaryRelease;
                _reader.MiddlePressed -= HandleMiddle;
                _reader.MiddleReleased -= HandleMiddleRelease;
            }
        }

        private void HandlePosition(Vector2 position)
        {
            _pointerScreenPosition = position;
        }

        private void HandlePrimary()
        {
            OnPrimaryPressed?.Invoke(_pointerScreenPosition);
        }

        private void HandlePrimaryRelease()
        {
            OnPrimaryReleased?.Invoke(_pointerScreenPosition);
        }

        private void HandleSecondary()
        {
            OnSecondaryPressed?.Invoke(_pointerScreenPosition);
        }

        private void HandleSecondaryRelease()
        {
            OnSecondaryReleased?.Invoke(_pointerScreenPosition);
        }

        private void HandleMiddle()
        {
            OnMiddlePressed?.Invoke(_pointerScreenPosition);
        }

        private void HandleMiddleRelease()
        {
            OnMiddleReleased?.Invoke(_pointerScreenPosition);
        }
    }
}
