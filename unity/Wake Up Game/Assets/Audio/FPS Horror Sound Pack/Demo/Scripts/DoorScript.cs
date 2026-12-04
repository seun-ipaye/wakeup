using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EtherealTerror
{
    public class doorScript : MonoBehaviour
    {
        [SerializeField] Animation anim;
        [SerializeField] string doorOpenAnimation;
        [SerializeField] string doorCloseAnimation;
        private bool doorOpen;

        private float cooldown;
        private AudioSource audioSource;

        [Header("Door Sounds")]
        [SerializeField] private AudioClip openSound;
        [SerializeField] private AudioClip closeSound;

        private void Start()
        {
            doorOpen = false;
            audioSource = GetComponent<AudioSource>();
        }

        public void UseDoor()
        {
            if (cooldown > 0)
            {
                return;
            }

            cooldown = 1;

            doorOpen = !doorOpen;

            if (doorOpen)
            {
                anim.Play(doorOpenAnimation);
                ///Play the door opening sound 
                if (audioSource != null && openSound != null)
                {
                    audioSource.PlayOneShot(openSound);
                }
            }
            else
            {
                anim.Play(doorCloseAnimation);

                ///play the door closing sound 
                if(audioSource != null && closeSound !=null)
                {
                    audioSource.PlayOneShot(closeSound);
                }
            }
        }

        private void FixedUpdate()
        {
            cooldown -= Time.deltaTime;
        }
    }
}