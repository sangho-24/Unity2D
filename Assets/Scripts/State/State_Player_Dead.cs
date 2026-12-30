using UnityEngine;
using UnityEngine.SceneManagement;

public class State_Player_Dead : PlayerState, IDeathState
{
    private float restartCounter;
    private bool isRestarting;
    public State_Player_Dead(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.rigidbody2D.linearVelocity = Vector2.zero;
        player.rigidbody2D.simulated = false;

        player.fx.enabled = false;


        isRestarting = false;
    }

    public override void Update()
    {
        base.Update();

        if (!isRestarting)
        {
            return;
        }

        restartCounter -= Time.unscaledDeltaTime;

        if (restartCounter <= 0f)
        {
            isRestarting = false;
            RestartStage();
        }
    }

    public void DeathEnd()
    {
        restartCounter = player.restartTime;
        isRestarting = true;
    }

    private void RestartStage()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
