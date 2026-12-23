// <copyright file="IntrastatSandboxChannel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Local test channel: nothing leaves the application. The file is checked for the shape the real service expects and answered with
/// a deterministic test protocol prefixed "SBX", which proves nothing to the customs authority.
/// </summary>
public sealed class IntrastatSandboxChannel : IIntrastatTransmissionChannel
{
    private const int ProtocolHexLength = 12;

    /// <inheritdoc/>
    public string Code => IntrastatTransmissionChannels.Sandbox;

    /// <inheritdoc/>
    public string Name => IntrastatTransmissionChannels.Sandbox;

    /// <inheritdoc/>
    public Task<IntrastatTransmissionReceipt> TransmitAsync(string fileName, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        var bytes = content.Span;
        var ascii = bytes.Length > 1 && bytes[^2] == '\r' && bytes[^1] == '\n';
        foreach (var value in bytes)
        {
            ascii &= value is (>= 0x20 and <= 0x7E) or (byte)'\r' or (byte)'\n';
        }

        if (!ascii)
        {
            throw new UpstreamFailureException("intrastat_transmission_failed", "The sandbox rejected the file: it must be ASCII with CR LF terminated records.");
        }

        var hash = SHA256.HashData([.. Encoding.ASCII.GetBytes(fileName + "\n"), .. bytes]);
        var protocol = "SBX" + Convert.ToHexString(hash)[..ProtocolHexLength];
        return Task.FromResult(new IntrastatTransmissionReceipt(protocol, "Accepted by the sandbox: test protocol, not sent to the customs authority."));
    }
}
