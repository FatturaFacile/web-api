// <copyright file="GenerateCuRecordsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Generates, or regenerates, the annual records of a tax year from the posted compensations.</summary>
/// <param name="TaxYear">The year.</param>
/// <param name="RecipientProfileId">The only recipient to generate; all of them when not set.</param>
public sealed record GenerateCuRecordsCommand(int? TaxYear, Guid? RecipientProfileId) : ICommand<IReadOnlyList<CuRecordDto>>, ITransactionalRequest;
