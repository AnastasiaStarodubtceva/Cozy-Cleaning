using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public virtual void HandleInput()
    {
        return;
    }

    private void Awake()
    {
        Game.InputHandler = this;
    }

    private void OnDestroy()
    {
        Game.InputHandler = null;
    }
}
