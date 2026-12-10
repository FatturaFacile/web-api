// <copyright file="ContractClauseFallbackDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A fallback wording of a clause as the API returns it (Laravel "ClauseResource").
/// </summary>
/// <param name="Id">The fallback.</param>
/// <param name="Rank">The rank; 1 is tried first.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The text.</param>
/// <param name="RequiresApproval">Whether using the fallback needs an approval.</param>
public sealed record ContractClauseFallbackDto(Guid Id, int Rank, string Title, string Body, bool RequiresApproval);
