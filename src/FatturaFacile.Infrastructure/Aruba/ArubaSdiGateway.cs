// <copyright file="ArubaSdiGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Infrastructure.Aruba;

/// <summary>
/// The SDI channel of the tenants that send through Aruba: their files go to <see cref="IArubaGateway"/>, every other channel is left
/// to the gateway it decorates. A refusal of Aruba is a result, as the SDI module expects, not an exception.
/// </summary>
/// <param name="inner">The gateway of the other channels.</param>
/// <param name="aruba">The Aruba gateway.</param>
public sealed class ArubaSdiGateway(ISdiGateway inner, IArubaGateway aruba) : ISdiGateway
{
    /// <inheritdoc/>
    public string? ChannelFor(Tenant tenant) => inner.ChannelFor(tenant);

    /// <inheritdoc/>
    public Task<SdiSendResult> SendAsync(Tenant tenant, string fileName, string xml, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(xml);
        return string.Equals(ChannelFor(tenant), SdiChannels.Aruba, StringComparison.Ordinal)
            ? UploadAsync(fileName, xml, cancellationToken)
            : inner.SendAsync(tenant, fileName, xml, cancellationToken);
    }

    private async Task<SdiSendResult> UploadAsync(string fileName, string xml, CancellationToken cancellationToken)
    {
        try
        {
            var receipt = await aruba.UploadInvoiceAsync(new ArubaUploadRequest(fileName, Encoding.UTF8.GetBytes(xml)), cancellationToken).ConfigureAwait(false);
            return new SdiSendResult(SdiChannels.Aruba, receipt.ArubaId, Error: null);
        }
        catch (UpstreamFailureException failure)
        {
            return new SdiSendResult(SdiChannels.Aruba, Identifier: null, failure.Message);
        }
    }
}
