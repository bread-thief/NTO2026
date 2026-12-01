using System.Collections.Generic;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Generators
{
    public class PinColor : MonoBehaviour
    {
        [SerializeField] private List<Color> _availableColors = new List<Color>();

        private void Awake()
        {
            MeshRenderer meshRenderer = gameObject.GetComponentInChildren<MeshRenderer>();

            if (meshRenderer != null)
            {
                meshRenderer.material.color = TakeColor();
            }
        }

        private Color TakeColor()
        {
            if (_availableColors.Count == 0)
            {
                return Color.white;
            }

            int randomIndex = Random.Range(0, _availableColors.Count);
            Color chosenColor = _availableColors[randomIndex];
            _availableColors.RemoveAt(randomIndex);

            return chosenColor;
        }
    }
}