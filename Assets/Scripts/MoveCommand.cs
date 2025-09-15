using UnityEngine;

public class MoveCommand : ICommand
{
    public Vector2 direction;
    public MoveCommand(Vector2 dir) { direction = dir; }
    public void Execute(GameObject actor)
    {
        // Implement movement logic here
        var pc = actor.GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.ApplyRecordedMove(direction);
        }
    }
}