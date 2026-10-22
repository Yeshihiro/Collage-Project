using UnityEngine;

namespace Project
{
    public class FloorTrap : MonoBehaviour
    {
        [SerializeField] private float _damage;
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<Player>(out _))
            {
                print($"{other.name}'ve been trapped and got {_damage} damage");
            }
        }
    }
}