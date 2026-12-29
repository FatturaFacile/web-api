// <copyright file="GetAffiliationCodeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>Reads the affiliation code of the company, creating it on first use.</summary>
public sealed record GetAffiliationCodeQuery : IRequest<AffiliationCodeDto>;
