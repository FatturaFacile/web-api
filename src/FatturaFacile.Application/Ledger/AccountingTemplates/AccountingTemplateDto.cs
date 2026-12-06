// <copyright file="AccountingTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// An accounting template as the API returns it (Laravel "AccountingTemplateResource"). The localized maps and the parameter and
/// line lists are written as the JSON they are stored in.
/// </summary>
/// <param name="Id">The template identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Category">The category.</param>
/// <param name="JournalType">The journal type.</param>
/// <param name="LedgerType">The ledger the posting goes to.</param>
/// <param name="Name">The name in the request locale.</param>
/// <param name="Names">The names by locale.</param>
/// <param name="Description">The description in the request locale, when any.</param>
/// <param name="Descriptions">The descriptions by locale, when any.</param>
/// <param name="Parameters">The parameters.</param>
/// <param name="Lines">The lines.</param>
/// <param name="IsSystem">Whether the template is a read-only system template.</param>
/// <param name="IsActive">Whether the template is offered.</param>
public sealed record AccountingTemplateDto(
    Guid Id,
    string Code,
    string Category,
    string JournalType,
    string LedgerType,
    string Name,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Names,
    string? Description,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Descriptions,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Parameters,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Lines,
    bool IsSystem,
    bool IsActive);
