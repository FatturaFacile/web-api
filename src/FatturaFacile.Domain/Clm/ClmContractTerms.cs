// <copyright file="ClmContractTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The commercial terms of a CLM contract.
/// </summary>
/// <param name="LegalEntityId">The legal entity that signs, or null.</param>
/// <param name="ContractNumber">The number, unique in the company.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description, or null.</param>
/// <param name="CounterpartyType">The kind of counterparty, see <see cref="ClmCounterpartyTypes"/>.</param>
/// <param name="CounterpartyId">The counterparty record, or null.</param>
/// <param name="CounterpartyName">The counterparty name, or null.</param>
/// <param name="Category">The category, see <see cref="ClmContractCategories"/>.</param>
/// <param name="EffectiveDate">The first day of the contract.</param>
/// <param name="InitialEndDate">The end of the current term, or null.</param>
/// <param name="RenewalType">The renewal type, see <see cref="ClmRenewalTypes"/>.</param>
/// <param name="RenewalTermMonths">The months a renewal adds, or null.</param>
/// <param name="TerminationNoticeDays">The days of notice before the end of the term.</param>
/// <param name="TotalContractValue">The total value.</param>
/// <param name="Currency">The currency (three letters).</param>
/// <param name="IndexationRule">The indexation rule, see <see cref="ClmIndexationRules"/>.</param>
/// <param name="IndexationPercentage">The indexation percentage, or null.</param>
/// <param name="NextIndexationDate">The next indexation day, or null.</param>
/// <param name="GoverningLaw">The governing law, see <see cref="ClmGoverningLaws"/>.</param>
/// <param name="OwnerUserId">The user who owns the contract, or null.</param>
/// <param name="RequiresDoubleSignatureArt1341">Whether the contract needs the second signature of Articles 1341 and 1342.</param>
/// <param name="MetadataJson">Free metadata as a JSON object, or null.</param>
public sealed record ClmContractTerms(
    Guid? LegalEntityId,
    string ContractNumber,
    string Title,
    string? Description,
    string CounterpartyType,
    Guid? CounterpartyId,
    string? CounterpartyName,
    string Category,
    DateOnly EffectiveDate,
    DateOnly? InitialEndDate,
    string RenewalType,
    int? RenewalTermMonths,
    int TerminationNoticeDays,
    decimal TotalContractValue,
    string Currency,
    string IndexationRule,
    decimal? IndexationPercentage,
    DateOnly? NextIndexationDate,
    string GoverningLaw,
    Guid? OwnerUserId,
    bool RequiresDoubleSignatureArt1341,
    string? MetadataJson);
