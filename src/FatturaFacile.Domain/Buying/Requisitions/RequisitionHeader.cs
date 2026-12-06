// <copyright file="RequisitionHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Requisitions;

/// <summary>
/// The editable header fields of a purchase requisition.
/// </summary>
/// <param name="Title">The title (blank falls back to the justification, then the number).</param>
/// <param name="DepartmentId">The department.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="Urgency">The urgency.</param>
/// <param name="DeliveryDate">The requested delivery date.</param>
/// <param name="Justification">The economic justification.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Notes">The notes.</param>
public sealed record RequisitionHeader(
    string? Title,
    Guid? DepartmentId,
    Guid? CostCenterId,
    Guid? ProjectId,
    string Urgency,
    DateOnly? DeliveryDate,
    string? Justification,
    string Currency,
    string? Notes);
