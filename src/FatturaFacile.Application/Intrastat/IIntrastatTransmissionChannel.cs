// <copyright file="IIntrastatTransmissionChannel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>Delivers a telematic file to the customs service.</summary>
public interface IIntrastatTransmissionChannel
{
    /// <summary>Gets the code a client asks for, see <see cref="Domain.Intrastat.IntrastatTransmissionChannels"/>.</summary>
    public string Code { get; }

    /// <summary>Gets the name recorded on the attempts.</summary>
    public string Name { get; }

    /// <summary>Delivers a file.</summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The content of the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the service answered.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">The file could not be delivered.</exception>
    public Task<IntrastatTransmissionReceipt> TransmitAsync(string fileName, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);
}
