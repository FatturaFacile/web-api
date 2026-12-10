// <copyright file="ContractClauseVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A version of a clause as the API returns it (Laravel "ClauseResource").
/// </summary>
/// <param name="Id">The version.</param>
/// <param name="VersionNo">The number of the version.</param>
/// <param name="Body">The text.</param>
/// <param name="ChangeNote">What changed.</param>
/// <param name="CreatedBy">The user who wrote it.</param>
/// <param name="CreatedAt">When it was written.</param>
public sealed record ContractClauseVersionDto(Guid Id, int VersionNo, string Body, string? ChangeNote, Guid? CreatedBy, DateTime? CreatedAt);
