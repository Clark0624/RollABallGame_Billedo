using UnityEngine;

public class OpenChestController : StateMachineBehaviour
{
    // Called when chest enters the "Open" animation
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("Chest opening animation started!");
        // You can play sound here
        // AudioSource.PlayClipAtPoint(openSound, animator.transform.position);
    }

    // Called when chest finishes the "Open" animation
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("Chest finished opening!");
        // Example: Enable reward inside chest
        Transform reward = animator.transform.Find("Reward"); 
        if (reward != null)
        {
            reward.gameObject.SetActive(true);
        }
    }
}
