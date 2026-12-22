// Stand-in written from how the rest of the project uses this class: the original was never committed.
// If you find the original (check Assets/OtherAssets on the computer where the game was made), delete this
// folder and use it instead.
using System;
using UnityEngine;

// On the trigger of each mirror: tells MirrorHandling that the player walked into it
public class Mirror : MonoBehaviour
{
    public static event Action onMirrorCollided;

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.layer == 7)
        {
            onMirrorCollided?.Invoke();
        }
    }
}
