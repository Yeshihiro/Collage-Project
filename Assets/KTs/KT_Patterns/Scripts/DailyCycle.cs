using UnityEngine;

namespace KTs.KT_Patterns.Scripts
{
    public class DailyCycle : MonoBehaviour
    {
        public Vector3 Axis;
        public float Speed;
        
        private void Update()
        {
            transform.Rotate(Axis, Speed * Time.deltaTime);
        }
    }
}