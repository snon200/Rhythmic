using UnityEngine;

/// <summary>
/// remember to disable visual components on the animated objects and enable them via their animation at the start
/// </summary>
public class AnimInOrder : MonoBehaviour
{
    [SerializeField] private float initialDelay; //time before start of first object's animation
    [SerializeField] private float animationDelay; //time between each object animation
    [SerializeField] private int objectsInPage; //number of objects to animate in the first page of items

    private int place;

    private Animation anim;

    private void Awake() => anim = GetComponent<Animation>();

    private void Start()
    {
        place = transform.GetSiblingIndex();
        if (place > objectsInPage) //animate instantly if object isnt in the first page
            place = 0;

        ReAnimate();
    }

    private void Animate()
    {
        anim.Play();
    }

    //play animation after specified delay
    public void ReAnimate()
    {
        Invoke(nameof(Animate), (place * animationDelay) + initialDelay);
    }
}