// <copyright file="OverrideDropshipmentVatSchemeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Forces the VAT scheme of a dropshipment.
/// </summary>
/// <param name="Id">The dropshipment.</param>
/// <param name="VatScheme">The scheme (see the dropship VAT schemes).</param>
/// <param name="Reason">The reason of the override (5 to 500 characters).</param>
public sealed record OverrideDropshipmentVatSchemeCommand(Guid Id, string? VatScheme, string? Reason) : ICommand<DropshipmentDto>, ITransactionalRequest;
