// <copyright file="RecordBenefitTestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Records the benefit test evidence of an agreement.</summary>
/// <param name="Id">The agreement.</param>
/// <param name="Verified">Whether the user declares the test passed.</param>
/// <param name="Description">The description of the benefit; empty keeps the saved one.</param>
/// <param name="Checklist">The ticked points.</param>
public sealed record RecordBenefitTestCommand(Guid Id, bool? Verified, string? Description, IReadOnlyList<BenefitCheckInput>? Checklist)
    : ICommand<AgreementDto>, ITransactionalRequest;
