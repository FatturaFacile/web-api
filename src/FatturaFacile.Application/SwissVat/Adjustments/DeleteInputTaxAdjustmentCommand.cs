// <copyright file="DeleteInputTaxAdjustmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// Deletes a draft input tax adjustment ("DELETE /api/v1/swiss-vat/adjustments/{id}").
/// </summary>
/// <param name="Id">The adjustment.</param>
public sealed record DeleteInputTaxAdjustmentCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
