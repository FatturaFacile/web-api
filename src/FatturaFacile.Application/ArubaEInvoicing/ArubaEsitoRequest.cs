// <copyright file="ArubaEsitoRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The answer of the buyer sent to Aruba.</summary>
/// <param name="SdiId">The identifier of the invoice at the SDI.</param>
/// <param name="InvoiceFilename">The name of the invoice file.</param>
/// <param name="Esito">The answer, see <see cref="Domain.ArubaEInvoicing.ArubaEsitoCodes"/>.</param>
/// <param name="Description">The reason of a refusal.</param>
/// <param name="Number">The number of the invoice.</param>
/// <param name="Year">The year of the invoice.</param>
/// <param name="Position">The position of the invoice in the file.</param>
public sealed record ArubaEsitoRequest(string SdiId, string InvoiceFilename, string Esito, string? Description, string? Number, int? Year, int? Position);
