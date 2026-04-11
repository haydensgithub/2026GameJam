using UnityEngine;

public class EnemyBrain : MonoBehaviour
{
    public PlayerBrain Player;
    public ControllableBody Body;
    public float StrafeSwitchInterval = 4;

    private bool StrafeLeft;
    private float StrafeDirectionTimer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void ParentStart()
    {
        if (Random.Range(0, 2) == 0) StrafeLeft = true;
        else StrafeLeft = false;
    }

    // Update is called once per frame
    void Update()
    {
        StrafeDirectionTimer += Time.deltaTime;
        if(StrafeDirectionTimer >= StrafeSwitchInterval)
        {
            if (Random.Range(0, 2) == 0) StrafeLeft = true;
            else StrafeLeft = false;
            StrafeDirectionTimer = 0;
        }
    }

    public virtual void BrainUpdate()
    {
    }

    public float DistanceToPlayer()
    {
        return Vector3.Distance(Player.currentBody.transform.position, Body.transform.position);
    }

    protected void LookAtPlayer()
    {
        Vector3 PlayerLoc = Player.currentBody.transform.position;
        PlayerLoc.y = Body.transform.position.y;
        Body.transform.LookAt(PlayerLoc);
    }

    protected void WalkToPlayer()
    {
        LookAtPlayer();

        if (StrafeLeft) Body.SetMoveInput(new Vector2(1f, 1f));
        else Body.SetMoveInput(new Vector2(-1f, 1f));
    }

    protected void RunFromPlayer()
    {
        LookAtPlayer();

        if (StrafeLeft) Body.SetMoveInput(new Vector2(1f, -1f));
        else Body.SetMoveInput(new Vector2(-1f, -1f));
    }
}
