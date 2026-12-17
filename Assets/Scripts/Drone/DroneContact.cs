using UnityEngine;

namespace SimulationCourse
{
    /// <summary>
    /// Следит за столкновениями дрона: если он ударился о перекладину рамки,
    /// сообщает об этом рамке — такой пролёт уже не засчитается как «чистый».
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneContact : MonoBehaviour
    {
        private void OnCollisionEnter(Collision collision)
        {
            // Коллайдер у перекладины (дочернего объекта), а компонент Gate — на корне рамки,
            // поэтому ищем его у родителей того, во что врезались.
            Gate gate = collision.collider.GetComponentInParent<Gate>();
            if (gate != null)
                gate.ReportTouch();
        }
    }
}
