// <copyright file="PreviewFiscalYearDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Builds the dossier of a fiscal year without storing it.</summary>
/// <param name="FiscalYear">The fiscal year.</param>
public sealed record PreviewFiscalYearDossierQuery(int FiscalYear) : IQuery<DossierDto>;
