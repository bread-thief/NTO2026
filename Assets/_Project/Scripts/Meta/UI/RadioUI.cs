using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Radio
{
    public class RadioUI : MonoBehaviour
    {
        [SerializeField] private GameObject _textBoxPanel;
        [SerializeField] private TextMeshProUGUI _textMeshProUGUI;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private float _darkenDuration = 0.4f;
        [SerializeField] private float _typewriterDelay = 0.1f;
        [SerializeField] private float _holdPerCharacter = 0.05f;
        [SerializeField] private float _minHoldDuration = 2f;
        [SerializeField] private AudioClip[] _mumbleClips;
        [SerializeField] private float _minPitch = 1.1f;
        [SerializeField] private float _maxPitch = 1.5f;

        public event Action OnMessagePrinted;
        public event Action OnTypingFinished;

        public IEnumerator PrintText(string text)
        {
            if (_textBoxPanel == null || _textMeshProUGUI == null)
            {
                yield break;
            }

            _textBoxPanel.SetActive(true);
            _textMeshProUGUI.text = text;
            _textMeshProUGUI.maxVisibleCharacters = 0;

            yield return new WaitForSecondsRealtime(_darkenDuration);

            for (int i = 1; i <= text.Length; i++)
            {
                _textMeshProUGUI.maxVisibleCharacters = i;
                if (i % 2 == 0 && (text[i - 1] != ' ' || text[i - 1] != '.'|| text[i - 1] != ','))
                {
                    PlayRandomMumble();
                }

                yield return new WaitForSeconds(_typewriterDelay);
            }

            OnTypingFinished?.Invoke();

            float holdDuration = Mathf.Max(_minHoldDuration, text.Length * _holdPerCharacter);
            yield return new WaitForSeconds(holdDuration);

            _textBoxPanel.SetActive(false);

            OnMessagePrinted?.Invoke();
        }

        public void ForceHide()
        {
            StopAllCoroutines();

            if (_textBoxPanel != null)
            {
                _textBoxPanel.SetActive(false);
            }

            if (_audioSource != null)
            {
                _audioSource.Stop();
            }

            if (_textMeshProUGUI != null)
            {
                _textMeshProUGUI.text = string.Empty;
                _textMeshProUGUI.maxVisibleCharacters = 0;
            }
        }

        private void PlayRandomMumble()
        {
            if (_mumbleClips.Length == 0 || _audioSource.isPlaying || _audioSource == null) return;

            _audioSource.pitch = UnityEngine.Random.Range(_minPitch, _maxPitch);
            AudioClip clip = _mumbleClips[UnityEngine.Random.Range(0, _mumbleClips.Length)];
            _audioSource.PlayOneShot(clip);
        }
    }
}