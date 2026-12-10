// <copyright file="ReadReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// The read receipt of a document.
/// </summary>
/// <param name="Id">The document.</param>
/// <param name="ReadAt">When the employee first opened it.</param>
public sealed record ReadReceiptDto(Guid Id, DateTime? ReadAt);
