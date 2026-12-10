// <copyright file="ClmClauseValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The content of a clause of a contract.
/// </summary>
/// <param name="TemplateId">The template the clause was cloned from, or null for a custom clause.</param>
/// <param name="Code">The code.</param>
/// <param name="Category">The category, see <see cref="ClmClauseCategories"/>.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The clause text.</param>
/// <param name="IsOnerousArt1341">Whether the clause is onerous under Articles 1341 and 1342 of the Italian Civil Code.</param>
/// <param name="IsCustomOverride">Whether the clause was written for this contract.</param>
/// <param name="ClauseVersion">The revision of the template the clause was cloned from.</param>
/// <param name="SortOrder">The position in the contract.</param>
public sealed record ClmClauseValues(
    Guid? TemplateId,
    string Code,
    string Category,
    string Title,
    string Body,
    bool IsOnerousArt1341,
    bool IsCustomOverride,
    int ClauseVersion,
    int SortOrder);
