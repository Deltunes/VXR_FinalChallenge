using UnityEngine;
using UnityEngine.InputSystem;

public class PlaySpookTest : MonoBehaviour
{
    private AudioSource spook;

    private void Start()
    {
        spook = GetComponent<AudioSource>();
    }
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            print("Play Sound!");
            spook.Play();
        }
    }
}
