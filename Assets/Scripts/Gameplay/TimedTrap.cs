using UnityEngine;
using System.Collections;

public class TimedTrap : MonoBehaviour
{
    public float activeDuration = 3f;
    public float inactiveDuration = 2f;

    private bool isActive = true;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>(); // get animator
        StartCoroutine(TrapCycle());
    }

    IEnumerator TrapCycle()
    {
        while (true)
        {
            isActive = true;
            anim.SetBool("Active", true); // play spike up

            yield return new WaitForSeconds(activeDuration);

            isActive = false;
            anim.SetBool("Active", false); // play spike down

            yield return new WaitForSeconds(inactiveDuration);
        }
    }

    public bool IsActive()
    {
        return isActive;
    }
}