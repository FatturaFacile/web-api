// <copyright file="PassiveInvoiceFileLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// The size limit of the FatturaPA uploads.
/// </summary>
public static class PassiveInvoiceFileLimits
{
    /// <summary>
    /// The largest file accepted, in bytes (10240 kilobytes).
    /// </summary>
    public const int MaxBytes = 10 * 1024 * 1024;
}
