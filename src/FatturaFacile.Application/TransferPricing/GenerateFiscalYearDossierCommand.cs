// <copyright file="GenerateFiscalYearDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Builds and stores the dossier of a fiscal year.</summary>
/// <param name="FiscalYear">The fiscal year.</param>
public sealed record GenerateFiscalYearDossierCommand(int FiscalYear) : ICommand<DossierDto>, ITransactionalRequest;
