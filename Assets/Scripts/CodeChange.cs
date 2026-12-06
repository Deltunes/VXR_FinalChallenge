using System.Linq;
using TMPro;
using UnityEngine;

public class CodeChange : MonoBehaviour
{
    [SerializeField] TextMeshPro code;
    [SerializeField] DoorLock door;
    [SerializeField] AudioClip[] buttonSounds;
    private AudioSource buttonSound;
    private int[] codeArr = {0, 0, 0, 0};
    private int[] correctCode = { 5, 2, 3, 2 };

    private void Start()
    {
        buttonSound = GetComponent<AudioSource>();
        code.text = string.Join("", codeArr);
    }

    public void incrementCode(int index)
    {
        if (codeArr[index] + 1 >= 10)
        {
            codeArr[index] = 0;
        }
        else
        {
            codeArr[index]++;
        }
        updateCode();
        MakeButtonSound(false, index);
    }

    public void decrementCode(int index)
    {
        if (codeArr[index] - 1 < 0)
        {
            codeArr[index] = 9;
        }
        else
        {
            codeArr[index]--;
        }
        updateCode();
        MakeButtonSound(true, index);
    }

    private void updateCode()
    {
        code.text = string.Join("", codeArr);
        if (codeArr.SequenceEqual(correctCode))
        {
            door.UnlockDoor();
        }
    }

    private void MakeButtonSound(bool dec, int index)
    {
        if (dec)
        {
            index += 4;
        }
        buttonSound.PlayOneShot(buttonSounds[index]);
    }
}
