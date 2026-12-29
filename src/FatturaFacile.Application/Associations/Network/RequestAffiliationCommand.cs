// <copyright file="RequestAffiliationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>As a parent body, asks a company to affiliate.</summary>
/// <param name="AffiliationCode">The code the affiliate gave.</param>
public sealed record RequestAffiliationCommand(string? AffiliationCode)
    : IRequest<AffiliationRequestDto>;
