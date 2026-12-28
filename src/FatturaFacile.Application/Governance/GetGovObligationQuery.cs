// <copyright file="GetGovObligationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Gets an obligation.</summary>
/// <param name="Id">The record.</param>
public sealed record GetGovObligationQuery(Guid Id) : IRequest<GovObligationDto>;
