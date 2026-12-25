// <copyright file="PostCustomsAssessmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Posts duty or import VAT of a decision to the ledger.</summary>
/// <param name="Id">The decision.</param>
public sealed record PostCustomsAssessmentCommand(Guid Id) : ICommand<CustomsLedgerPostingDto>;
