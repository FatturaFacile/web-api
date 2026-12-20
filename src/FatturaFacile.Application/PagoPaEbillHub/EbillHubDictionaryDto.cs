// <copyright file="EbillHubDictionaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>The values the screens of the eBill hub offer.</summary>
public sealed record EbillHubDictionaryDto
{
    /// <summary>Gets the networks.</summary>
    public IReadOnlyList<string> Networks { get; init; } = [];

    /// <summary>Gets the fallback channels.</summary>
    public IReadOnlyList<string> FallbackChannels { get; init; } = [];

    /// <summary>Gets the statuses of a subscription.</summary>
    public IReadOnlyList<string> SubscriptionStatuses { get; init; } = [];

    /// <summary>Gets the statuses of a transmission.</summary>
    public IReadOnlyList<string> TransmissionStatuses { get; init; } = [];

    /// <summary>Gets the providers.</summary>
    public IReadOnlyList<string> Providers { get; init; } = [];

    /// <summary>Gets the companies of the tenant.</summary>
    public IReadOnlyList<EbillHubCompanyDto> Companies { get; init; } = [];
}
