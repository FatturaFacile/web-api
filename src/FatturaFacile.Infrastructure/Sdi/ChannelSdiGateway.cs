// <copyright file="ChannelSdiGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// The channels that need no external provider: "manual" (the user uploads the downloaded file) and "local" (a
/// development stand-in). Every other channel is refused.
/// </summary>
/// <param name="options">The installation settings.</param>
public sealed class ChannelSdiGateway(IOptions<SdiOptions> options) : ISdiGateway
{
    private const string NoProvider = "none";
    private const string RootElement = "FatturaElettronica";

    /// <inheritdoc/>
    public string? ChannelFor(Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        var channel = string.IsNullOrWhiteSpace(tenant.SdiChannel) ? options.Value.DefaultChannel : tenant.SdiChannel;
        return string.IsNullOrWhiteSpace(channel) ? null : channel;
    }

    /// <inheritdoc/>
    public Task<SdiSendResult> SendAsync(Tenant tenant, string fileName, string xml, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(xml);
        return Task.FromResult(Send(ChannelFor(tenant), fileName, xml));
    }

    private static SdiSendResult Send(string? channel, string fileName, string xml) => channel switch
    {
        null => new SdiSendResult(NoProvider, Identifier: null, "No SDI channel is configured for this company."),
        SdiChannels.Manual => new SdiSendResult(channel, Path.GetFileName(fileName).Split('.')[0], Error: null),
        SdiChannels.Local => xml.Contains(RootElement, StringComparison.Ordinal)
            ? new SdiSendResult(channel, Guid.NewGuid().ToString(), Error: null)
            : new SdiSendResult(channel, Identifier: null, "The file is not a FatturaPA document."),
        _ => new SdiSendResult(channel, Identifier: null, $"The SDI channel \"{channel}\" is not available in this installation."),
    };
}
