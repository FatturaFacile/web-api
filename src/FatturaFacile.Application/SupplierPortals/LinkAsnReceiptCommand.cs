// <copyright file="LinkAsnReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Books a posted goods receipt on a notice.
/// </summary>
/// <param name="Id">The notice.</param>
/// <param name="PurchaseReceiptId">The goods receipt.</param>
public sealed record LinkAsnReceiptCommand(
    Guid Id,
    Guid? PurchaseReceiptId) : IRequest<AsnDto>;
