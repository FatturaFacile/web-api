// <copyright file="ClmClauseInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// A clause sent with a contract: a custom clause when a contract is drafted, a clause that replaces the stored ones when a
/// contract is changed.
/// </summary>
/// <param name="ClauseTemplateId">The template the clause comes from, or null.</param>
/// <param name="ClauseCode">The code.</param>
/// <param name="Category">The category.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The clause text.</param>
/// <param name="IsOnerousArt1341">Whether the clause is onerous under Articles 1341 and 1342.</param>
/// <param name="IsCustomOverride">Whether the clause was written for the contract.</param>
public sealed record ClmClauseInput(
    Optional<Guid?> ClauseTemplateId,
    Optional<string?> ClauseCode,
    Optional<string?> Category,
    Optional<string?> Title,
    Optional<string?> Body,
    Optional<bool?> IsOnerousArt1341,
    Optional<bool?> IsCustomOverride);
