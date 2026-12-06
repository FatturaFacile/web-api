// <copyright file="CallOffOrderDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// A call-off purchase order that passed the rules of the agreement and waits to be written by the purchase order module.
/// The order is a draft of type "blanket_release" for the supplier of the agreement.
/// </summary>
/// <param name="SupplierContractId">The agreement.</param>
/// <param name="SupplierId">The supplier of the agreement.</param>
/// <param name="Currency">The currency of the agreement.</param>
/// <param name="OrderDate">The order date.</param>
/// <param name="ExpectedDeliveryDate">The expected delivery date.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="Notes">The notes.</param>
/// <param name="NetAmount">The net amount of the order.</param>
/// <param name="Lines">The lines of the order.</param>
public sealed record CallOffOrderDraft(
    Guid SupplierContractId,
    Guid SupplierId,
    string Currency,
    DateOnly OrderDate,
    DateOnly ExpectedDeliveryDate,
    Guid? CostCenterId,
    Guid? ProjectId,
    string Notes,
    decimal NetAmount,
    IReadOnlyList<CallOffLineDraft> Lines);
