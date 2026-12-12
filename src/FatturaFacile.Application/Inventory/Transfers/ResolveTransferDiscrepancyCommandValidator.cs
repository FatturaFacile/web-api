// <copyright file="ResolveTransferDiscrepancyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Validates <see cref="ResolveTransferDiscrepancyCommand"/> (the legacy "ResolveTransferDiscrepancyRequest").
/// </summary>
public sealed class ResolveTransferDiscrepancyCommandValidator : AbstractValidator<ResolveTransferDiscrepancyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResolveTransferDiscrepancyCommandValidator"/> class.
    /// </summary>
    public ResolveTransferDiscrepancyCommandValidator()
    {
        this.Required(c => c.Resolution.Value, "resolution");
        this.OneOf(c => c.Resolution.Value, "resolution", TransferDiscrepancy.Resolutions);
    }
}
