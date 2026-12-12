// <copyright file="RepairInvoiceResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// The invoice of a repair (Laravel "RepairOrderController::invoice").
/// </summary>
/// <param name="RepairOrder">The repair order.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="TotalGross">The grand total of the invoice.</param>
/// <param name="Created">Whether the invoice was created now; false when the repair was invoiced already.</param>
public sealed record RepairInvoiceResultDto(RepairOrderDto RepairOrder, Guid InvoiceId, string InvoiceNumber, decimal TotalGross, [property: JsonIgnore] bool Created);
