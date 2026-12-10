// <copyright file="PayslipPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// A page of the document drawer of an employee.
/// </summary>
/// <param name="Items">The documents of the page.</param>
/// <param name="Total">The number of documents that match, all pages together.</param>
public sealed record PayslipPage(IReadOnlyList<PayslipDocumentDto> Items, int Total);
