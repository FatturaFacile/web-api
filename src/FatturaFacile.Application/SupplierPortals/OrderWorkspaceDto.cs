// <copyright file="OrderWorkspaceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A purchase order of the supplier for collaboration.</summary>
/// <param name="Id">The order.</param>
/// <param name="OrderNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="Date">The date.</param>
/// <param name="ExpectedDeliveryDate">The requested delivery date.</param>
/// <param name="PromisedDeliveryDate">The promised date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The VAT total.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="PaymentTermsCode">The payment terms.</param>
/// <param name="Incoterms">The delivery terms.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Confirmation">The latest confirmation.</param>
/// <param name="Collaboration">The possible actions.</param>
public sealed record OrderWorkspaceDto(Guid Id, string OrderNumber, string Status, DateOnly Date, DateOnly? ExpectedDeliveryDate, DateOnly? PromisedDeliveryDate, string Currency, string TotalNet, string TotalTax, string TotalGross, string? PaymentTermsCode, string? Incoterms, IReadOnlyList<OrderWorkspaceLineDto> Lines, WorkspaceConfirmationDto? Confirmation, OrderCollaborationDto Collaboration);
