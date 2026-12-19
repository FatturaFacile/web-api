// <copyright file="ExpenseCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>An expense category as the client offers it.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name, when the company names it.</param>
/// <param name="NameKey">The translation key of the name.</param>
/// <param name="IsMeal">True for a meal.</param>
/// <param name="IsLodging">True for lodging.</param>
/// <param name="IsTransport">True for a transport.</param>
/// <param name="IsMileage">True for a mileage claim.</param>
/// <param name="VatRecoverable">True when the VAT can be recovered.</param>
/// <param name="RequiresReceipt">True when a receipt is needed.</param>
public sealed record ExpenseCategoryDto(
    Guid Id,
    string Code,
    string? Name,
    string NameKey,
    bool IsMeal,
    bool IsLodging,
    bool IsTransport,
    bool IsMileage,
    bool VatRecoverable,
    bool RequiresReceipt);
