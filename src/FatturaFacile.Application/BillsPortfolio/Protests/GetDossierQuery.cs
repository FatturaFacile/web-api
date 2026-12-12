// <copyright file="GetDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Shows a protest case.</summary>
/// <param name="Id">The case.</param>
public sealed record GetDossierQuery(Guid Id) : IQuery<DossierDto>;
