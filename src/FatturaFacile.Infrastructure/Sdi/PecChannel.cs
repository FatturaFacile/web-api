// <copyright file="PecChannel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// The connection to a mail server, which may switch to TLS after "STARTTLS". The channel owns no stream: whoever
/// created them disposes them.
/// </summary>
/// <param name="initial">The stream in use at the start.</param>
/// <param name="secured">The stream to use after the upgrade, <see langword="null"/> when no upgrade is needed.</param>
/// <param name="handshake">Negotiates TLS on the secured stream.</param>
internal sealed class PecChannel(Stream initial, Stream? secured = null, Func<CancellationToken, Task>? handshake = null)
{
    private bool upgraded;

    /// <summary>Gets a value indicating whether the connection must be upgraded before the login.</summary>
    public bool NeedsUpgrade => secured is not null && !upgraded;

    /// <summary>Gets the stream to talk through.</summary>
    public Stream Stream => upgraded ? secured! : initial;

    /// <summary>
    /// Switches to TLS.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task completing when the connection is secured.</returns>
    public async Task UpgradeAsync(CancellationToken cancellationToken)
    {
        if (handshake is not null)
        {
            await handshake(cancellationToken).ConfigureAwait(false);
        }

        upgraded = true;
    }
}
