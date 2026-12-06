// <copyright file="PurchaseReturnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A purchase return as the return resource of the procurement module shows it.
/// </summary>
/// <param name="Id">The return.</param>
/// <param name="ReturnNumber">The number of the return.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="ReturnDate">The day of the return.</param>
/// <param name="Status">The status.</param>
/// <param name="TotalAmount">The value of the returned goods (a JSON number, as Laravel shows it).</param>
/// <param name="Reason">The reason of the return.</param>
/// <param name="CreatedAt">When the return was created.</param>
/// <param name="Lines">The lines, or <see langword="null"/> when they are not loaded.</param>
public sealed record PurchaseReturnDto(
    Guid Id,
    string ReturnNumber,
    Guid PurchaseOrderId,
    Guid SupplierId,
    DateOnly ReturnDate,
    string Status,
    decimal TotalAmount,
    string? Reason,
    DateTime? CreatedAt,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PurchaseReturnLineDto>? Lines = null);
