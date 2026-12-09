// <copyright file="GeneratedSdiXmlDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The generated file of an invoice.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="FileName">The file name.</param>
/// <param name="SdiStatus">The SDI status.</param>
/// <param name="TransmissionFormat">The transmission format.</param>
/// <param name="Valid">Whether the file honours the schema.</param>
/// <param name="SchemaErrors">The schema violations.</param>
public sealed record GeneratedSdiXmlDto(Guid InvoiceId, string FileName, string SdiStatus, string TransmissionFormat, bool Valid, IReadOnlyList<string> SchemaErrors)
{
    /// <summary>
    /// Gets the file itself, only returned by the sales route.
    /// </summary>
    [JsonIgnore]
    public string Xml { get; init; } = string.Empty;
}
