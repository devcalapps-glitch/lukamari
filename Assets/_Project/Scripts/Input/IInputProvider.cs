namespace Lukamari.Input
{
    /// <summary>
    /// Unified input contract for Single-Player and 1v4 Multiplayer.
    /// Characters never read hardware input directly; they consume an IInputProvider
    /// (LocalPlayerInput, AIControllerInput, or NetworkInput) to enable 1-frame bot backfill.
    /// </summary>
    public interface IInputProvider
    {
        InputFrame GetInput();
    }
}
