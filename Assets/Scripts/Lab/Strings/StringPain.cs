using UnityEngine;
using TMPro; // Make sure to use TextMeshPro

namespace Lab.Strings
{
    public class StringPain : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timerText;

        private float _time;

        void Update()
        {
            _time += Time.deltaTime;

            // PAIN POINT: This creates a new string object every single frame.
            // "Time: " + "1.01" -> "Time: 1.01" (new string)
            // "Time: " + "1.02" -> "Time: 1.02" (another new string)
            timerText.text = "Time: " + _time.ToString("F2");
        }
    }
}