// <copyright file="DecideNetworkConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>As an affiliate, gives or withdraws the consent to share aggregated figures.</summary>
/// <param name="Id">The affiliation.</param>
/// <param name="Grant">Whether the consent is given instead of withdrawn.</param>
public sealed record DecideNetworkConsentCommand(Guid Id, bool Grant)
    : IRequest<NetworkLinkDto>;
