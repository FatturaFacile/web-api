// <copyright file="RecordInternalTransferCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Records an internal transfer.</summary>
/// <param name="FromCenterId">The supplying center.</param>
/// <param name="ToCenterId">The receiving center.</param>
/// <param name="TransferDate">The date.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity; one by default.</param>
/// <param name="UnitCost">The standard cost per unit.</param>
/// <param name="PricingRule">The rule; that of the supplying center by default.</param>
/// <param name="MarkupPct">The mark-up; that of the supplying center by default.</param>
/// <param name="TransferPrice">The agreed price per unit.</param>
/// <param name="Reference">The reference.</param>
public sealed record RecordInternalTransferCommand(
    Guid? FromCenterId,
    Guid? ToCenterId,
    DateOnly? TransferDate,
    string? Description,
    decimal? Quantity,
    decimal? UnitCost,
    string? PricingRule,
    decimal? MarkupPct,
    decimal? TransferPrice,
    string? Reference)
    : ICommand<InternalTransferDto>, ITransactionalRequest;
