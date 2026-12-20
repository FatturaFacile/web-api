// <copyright file="ArubaInvoiceState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The state of an invoice at Aruba.</summary>
/// <param name="Status">The state, see <see cref="ArubaInvoiceStatuses"/>.</param>
/// <param name="StatusCode">The numeric state code of Aruba.</param>
/// <param name="StatusDescription">The description of the state.</param>
/// <param name="SdiId">The identifier of the invoice at the SDI, once it is known.</param>
/// <param name="PddAvailable">Whether Aruba keeps the proof of preservation.</param>
/// <param name="AsyncErrors">The errors Aruba reported after it accepted the file.</param>
/// <param name="UpdatedAt">When Aruba last changed the invoice.</param>
public sealed record ArubaInvoiceState(
    string Status,
    int? StatusCode,
    string? StatusDescription,
    string? SdiId,
    bool PddAvailable,
    IReadOnlyList<ArubaAsyncError> AsyncErrors,
    DateTime UpdatedAt);
