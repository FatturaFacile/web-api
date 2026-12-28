// <copyright file="OmniWebhookAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The public callback address of an account.</summary>
public static class OmniWebhookAddress
{
    /// <summary>Builds the address.</summary>
    /// <param name="publicBase">The public address of the API.</param>
    /// <param name="channelType">The channel type.</param>
    /// <param name="accountId">The account.</param>
    /// <returns>The address.</returns>
    [SuppressMessage("Design", "CA1055:URI-like return values should not be strings", Justification = "Returned as text.")]
    public static string For(Uri publicBase, string channelType, Guid accountId)
    {
        ArgumentNullException.ThrowIfNull(publicBase);
        return $"{publicBase.AbsoluteUri.TrimEnd('/')}/api/v1/webhooks/omnichannel/{OmniChannelTypes.Family(channelType)}/{accountId:D}";
    }
}
