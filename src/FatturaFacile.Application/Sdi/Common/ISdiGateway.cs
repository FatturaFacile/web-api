// <copyright file="ISdiGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// Hands a file to the SDI channel of a tenant.
/// </summary>
public interface ISdiGateway
{
    /// <summary>
    /// The channel the tenant sends through.
    /// </summary>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The channel, or <see langword="null"/> when none is chosen.</returns>
    public string? ChannelFor(Tenant tenant);

    /// <summary>
    /// Transmits a file.
    /// </summary>
    /// <param name="tenant">The tenant.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="xml">The file.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The answer of the channel; a refusal is a result, not an exception.</returns>
    public Task<SdiSendResult> SendAsync(Tenant tenant, string fileName, string xml, CancellationToken cancellationToken);
}
