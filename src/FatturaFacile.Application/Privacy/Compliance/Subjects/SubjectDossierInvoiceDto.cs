// <copyright file="SubjectDossierInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// An invoice of the exported contact.
/// </summary>
/// <param name="Id">The invoice identifier.</param>
/// <param name="InvoiceNumber">The number.</param>
/// <param name="Date">The invoice date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The tax total.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PaymentStatus">The payment status.</param>
public sealed record SubjectDossierInvoiceDto(Guid Id, string InvoiceNumber, DateOnly Date, DateOnly? DueDate, decimal TotalNet, decimal TotalTax, decimal TotalGross, string Currency, string PaymentStatus);
