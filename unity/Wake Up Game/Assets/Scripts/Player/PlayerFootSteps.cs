using UnityEngine;

/// <summary>
/// plays footstep sounds when the player is moving on the ground
/// requires CharacterController and AudioSource components on the player
/// </summary>

public class PlayerFootSteps : MonoBehaviour

{   
    /// <summary>
    /// can select an array of audio clips used for footstep sounds
    /// </summary>
    [Header("Footstep Sounds")]
    public AudioClip[] footstepSounds;

    /// <summary>
    /// the control to adjust the speed and volume of the footsteps
    /// </summary>
    [Header("Footstep Settings")]
    public float stepInterval = 0.5f;
    public float volume = 0.2f;

    /// <summary>
    /// references to the player 
    /// </summary>
    private AudioSource audioSource; //plays the footstep sounds
    private CharacterController controller; //CharacterController checks if the player is grounded and moving

    /// <summary>
    /// this is a timer to know when the next footstep will play
    /// </summary>
    private float stepTimer;

    /// <summary>
    /// tracks which sound should play next
    /// </summary>
    private int currentStep = 0;
    
    /// Stores the players's positon from the previous frame
    private Vector3 previousPosition;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        controller = GetComponent<CharacterController>();

        previousPosition = transform.position;
    }

    void Update()
    {
        ///Calculate how far the player actually moved
        Vector3 movement = transform.position - previousPosition;

        ///Store the position for the next frame
        previousPosition = transform.position;

        ///Ignore Vertical movement
        movement.y = 0f;

        ///Calculate horizontal movement speed
        float speed = Time.deltaTime > 0f ? movement.magnitude / Time.deltaTime : 0f;

        /// Only play footsteps when grounded and actually moving 
        if (controller.isGrounded && speed > 0.1f)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                PlayFootstep();
                stepTimer = stepInterval;
            }
        }
        else
        {
            ///Reset the time when the player stops
            stepTimer = 0f;
        }
    } 
        void PlayFootstep()
        {   
            ///if no sounds are added to array do nothing
            if (footstepSounds.Length == 0)
                return;
            
            ///select the next footstep from the array
            AudioClip clip = footstepSounds[currentStep];
            
        ///randomizes the pitch in order to make the footsteps more natural sounding
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            
            ///play the selected footstep sound at the set volume
            audioSource.PlayOneShot(clip, volume);
            
            ///goes through the footstep array and then return to the beginning after the last one
            currentStep = (currentStep + 1) % footstepSounds.Length;
        }

    }