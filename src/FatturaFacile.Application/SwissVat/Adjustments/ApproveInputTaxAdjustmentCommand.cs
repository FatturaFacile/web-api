// <copyright file="ApproveInputTaxAdjustmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// Approves a draft input tax adjustment, which freezes it ("POST /api/v1/swiss-vat/adjustments/{id}/approve").
/// </summary>
/// <param name="Id">The adjustment.</param>
public sealed record ApproveInputTaxAdjustmentCommand(Guid Id) : ICommand<SwissVatAdjustmentDto>, ITransactionalRequest;
