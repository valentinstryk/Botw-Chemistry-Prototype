using TMPro;
using UnityEngine;

namespace DefaultNamespace
{
    public class FireButtonTrigger : MonoBehaviour
    {
        private bool _canClick = false;
        private bool _isButtonClicked = false;
        [SerializeField] private GameObject firePrefab;
        [SerializeField] private Transform firePos;
        [SerializeField] private TextMeshProUGUI text;

        void OnTriggerEnter(Collider other)
        {
            _canClick = true;
            text.gameObject.SetActive(true);
        }

        void OnTriggerExit(Collider other)
        {
            _canClick = false;
            text.gameObject.SetActive(false);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.E) && _canClick)
            {
                if (_isButtonClicked) return;
                _isButtonClicked = true;
                Instantiate(firePrefab, firePos.transform.position, Quaternion.identity);
            }
        }
    }
}