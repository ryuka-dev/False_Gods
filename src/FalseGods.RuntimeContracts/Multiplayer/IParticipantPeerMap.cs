using FalseGods.RuntimeContracts.Transport;

namespace FalseGods.RuntimeContracts.Multiplayer
{
    /// <summary>
    /// Maps a player in this machine's game to the session peer that owns it, so the authoritative host can
    /// address a decision about a specific player (e.g. boss damage) to the right client
    /// (Docs/DependencyRules.md §3 — an explicit, owned identity mapping).
    /// </summary>
    /// <remarks>
    /// <para>Implemented by the optional ST adapter, which asks the session layer whose player a unit is. Only
    /// <b>remote</b> players resolve: the local player is not a remote peer, so a caller checks its own local
    /// player separately and treats a unit that does not resolve as local-or-unknown. The mapping is
    /// host-meaningful — a client keeps no per-peer players and resolves nothing.</para>
    /// <para>The player crosses this seam as <see cref="object"/> for the same reason it does in
    /// <see cref="IPlayerLifeQuery"/>: what identifies a player is a game-engine type this assembly may not
    /// name. It is deliberately not a roster index: the session layer keeps its own numbering for the players
    /// it adds, and that numbering can change when a player is registered again.</para>
    /// </remarks>
    public interface IParticipantPeerMap
    {
        /// <summary>The peer that owns <paramref name="playerUnit"/>, when that player is a remote peer's; false
        /// for the local player, for anything that is not a player, and whenever the session cannot tell.</summary>
        bool TryGetRemotePeer(object playerUnit, out SessionPeerId peer);
    }
}
