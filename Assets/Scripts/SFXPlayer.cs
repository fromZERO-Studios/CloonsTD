using UnityEngine;
using UnityEngine.Audio;

namespace CloonsTD {
    public class SFXPlayer : MonoBehaviour
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _popClip;

        public void PlayPop() {
            _audioSource.PlayOneShot(_popClip);
        }

        [ContextMenu("PlayPop Testing")]
        private void TestPop() {
            PlayPop();
        }
        
    }   
}
