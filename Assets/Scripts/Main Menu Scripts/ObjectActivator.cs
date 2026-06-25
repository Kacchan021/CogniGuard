using UnityEngine;

public class ObjectActivator : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;
    [SerializeField] private Animator anim;

    void Start()
    {
        if (targetObject != null)
        {
            anim = targetObject.GetComponent<Animator>();
        }
    }

    public void ActivateAndPlay()
    {
        targetObject.SetActive(true);

        if (anim != null)
        {
            anim.SetTrigger("StartAnimation"); 
        }
    }
}