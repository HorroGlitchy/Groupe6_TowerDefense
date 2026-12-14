using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneBehaviour : StateMachineBehaviour
{
    [SerializeField] private string sceneName;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (sceneName != null)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
