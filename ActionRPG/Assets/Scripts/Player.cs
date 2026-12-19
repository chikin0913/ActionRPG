using UnityEngine;

namespace ActionRPG
{
    public class Player : MonoBehaviour
    {
        void Awake()
        {
            GetComponent<Animation>();
        }
    }
}