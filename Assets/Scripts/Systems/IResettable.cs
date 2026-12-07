namespace EchoFault.Systems
{
    /// <summary>
    /// Implemented by traps and moving platforms that should reset cleanly
    /// when the player respawns at a checkpoint.
    /// </summary>
    public interface IResettable
    {
        void ResetState();
    }
}
