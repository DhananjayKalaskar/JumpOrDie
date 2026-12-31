using UnityEngine;

namespace JumpOrDie.Game
{
    public class EffectsManager : MonoBehaviour
    {
        [SerializeField] private ParticleSystem confetti;
        [SerializeField] private ParticleSystem landingDust;
        [SerializeField] private ParticleSystem tileDebris;
        [SerializeField] private ParticleSystem repairSparkle;

        public void PlayConfetti(Vector3 position, float size) => Spawn(confetti, position, size);
        public void PlayDust(Vector3 position) => Spawn(landingDust, position, 1f);
        public void PlayDebris(Vector3 position) => Spawn(tileDebris, position, 1f);
        public void PlaySparkle(Vector3 position) => Spawn(repairSparkle, position, 1.5f);

        private void Spawn(ParticleSystem prefab, Vector3 position, float size)
        {
            if (prefab == null)
            {
                return;
            }

            // -90 on X makes the particles shoot upwards. The prefab destroys itself when done.
            ParticleSystem effect = Instantiate(prefab, position, Quaternion.Euler(-90f, 0f, 0f));
            effect.transform.localScale = Vector3.one * size;
        }
    }
}
