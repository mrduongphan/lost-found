using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialBelt : MonoBehaviour
{
    [SerializeField] Tutorial tutorial;
    private void OnCollisionExit(Collision collision)
    {
        GameEvents.OnSetDragDone();
        tutorial.CountItemOnBelt--;
        collision.transform.SetParent(null);
    }
}
