// <copyright file="OaiInvoiceXmlCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The outcome of the validation of a FatturaPA XML.</summary>
/// <param name="Valid">Whether the service accepts it.</param>
/// <param name="Message">The message of the service.</param>
/// <param name="Details">The errors of the service.</param>
/// <param name="Document">The header facts.</param>
public sealed record OaiInvoiceXmlCheckDto(bool Valid, string? Message, JsonElement? Details, OaiFatturaFacts Document);
