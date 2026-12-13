// <copyright file="CollectionDictionaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Dictionary;

/// <summary>The value lists of the collections; their labels are the "collections.*" translations.</summary>
/// <param name="Country">The country of the company.</param>
/// <param name="BatchTypes">The remittance types of the country.</param>
/// <param name="SchemeTypes">The mandate schemes.</param>
/// <param name="SequenceTypes">The sequence types.</param>
/// <param name="MandateStatuses">The mandate statuses.</param>
/// <param name="FacilityTypes">The credit facilities.</param>
/// <param name="AccountingModes">The accounting modes.</param>
/// <param name="BatchStatuses">The remittance statuses.</param>
/// <param name="ItemStatuses">The item statuses.</param>
/// <param name="ReturnTypes">The return types.</param>
/// <param name="RTransactions">The R-transactions.</param>
/// <param name="RiskStatuses">The risk statuses.</param>
/// <param name="TrafficLights">The traffic lights.</param>
/// <param name="ReturnFormats">The return file formats of the country.</param>
/// <param name="ReasonCodes">The return reasons.</param>
public sealed record CollectionDictionaryDto(
    string Country,
    IReadOnlyList<string> BatchTypes,
    IReadOnlyList<string> SchemeTypes,
    IReadOnlyList<string> SequenceTypes,
    IReadOnlyList<string> MandateStatuses,
    IReadOnlyList<string> FacilityTypes,
    IReadOnlyList<string> AccountingModes,
    IReadOnlyList<string> BatchStatuses,
    IReadOnlyList<string> ItemStatuses,
    IReadOnlyList<string> ReturnTypes,
    IReadOnlyList<string> RTransactions,
    IReadOnlyList<string> RiskStatuses,
    IReadOnlyList<string> TrafficLights,
    IReadOnlyList<string> ReturnFormats,
    IReadOnlyList<ReturnReasonCode> ReasonCodes);
