using System;
using FalseGods.RuntimeContracts.Multiplayer;
using FalseGods.RuntimeContracts.Transport;
using SULFURTogether.Api;
using ILogger = FalseGods.RuntimeContracts.Diagnostics.ILogger;

namespace FalseGods.Integration.SulfurTogether
{
    /// <summary>
    /// <see cref="IParticipantPeerMap"/> over the session bridge: asks SULFUR Together which peer a player unit
    /// belongs to, and maps the answer through the adapter's <see cref="StPeerDirectory"/>.
    /// </summary>
    /// <remarks>
    /// <para>The bridge answers for the local player too, with the local peer id; that is not a remote peer, so it
    /// does not resolve here.</para>
    /// <para>An ST build without the lookup is not a crash: the failure is remembered and logged once, and no
    /// player resolves, so the host's decisions about remote players are dropped by the caller.</para>
    /// </remarks>
    internal sealed class StParticipantPeerMap : IParticipantPeerMap
    {
        private readonly StPeerDirectory _peers;
        private readonly ILogger? _logger;
        private bool _unavailable;

        public StParticipantPeerMap(StPeerDirectory peers, ILogger? logger = null)
        {
            _peers = peers ?? throw new ArgumentNullException(nameof(peers));
            _logger = logger;
        }

        public bool TryGetRemotePeer(object playerUnit, out SessionPeerId peer)
        {
            peer = default;
            if (playerUnit is null || _unavailable)
            {
                return false;
            }

            try
            {
                return TryResolve(playerUnit, out peer);
            }
            catch (Exception exception)
            {
                // Most likely an ST without this lookup. Stop asking rather than throwing on every hit.
                _unavailable = true;
                _logger?.LogWarning($"[st-peers] the session layer cannot say whose player a unit is "
                    + $"({exception.Message}); hits on remote players cannot be delivered. Update SULFUR Together.");
                return false;
            }
        }

        // Kept apart so a missing bridge member fails when this method is first compiled, inside the caller's try.
        private bool TryResolve(object playerUnit, out SessionPeerId peer)
        {
            peer = default;
            if (!NetSessionInfo.TryGetPeerOf(playerUnit, out var bridgeId)
                || string.IsNullOrEmpty(bridgeId)
                || string.Equals(bridgeId, NetSessionInfo.LocalPeerId, StringComparison.Ordinal))
            {
                return false;
            }

            peer = _peers.Map(bridgeId);
            return true;
        }
    }
}
