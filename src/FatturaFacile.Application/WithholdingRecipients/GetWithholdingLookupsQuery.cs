// <copyright file="GetWithholdingLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Gets the regimes, causals and statutory parameters.</summary>
public sealed record GetWithholdingLookupsQuery : IRequest<WithholdingLookupsDto>;
