using UnityEngine;

public class PortalAppearance : MonoBehaviour
{
    public PlayerPuzzlePiece playerPieces;
    public MenuStateTrigger portal;
    public Renderer portalRenderer;

    public Material lockedMaterial;
    public Material unlockedMaterial;

    void Update()
    {
        if (playerPieces == null || portal == null || portalRenderer == null)
        {
            return;
        }

        if (playerPieces.GetPieceCount() >= portal.requiredPieces)
        {
            portalRenderer.sharedMaterial = unlockedMaterial;
        }
        else
        {
            portalRenderer.sharedMaterial = lockedMaterial;
        }
    }
}
