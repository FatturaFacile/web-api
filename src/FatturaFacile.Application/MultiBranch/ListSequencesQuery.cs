// <copyright file="ListSequencesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Lists the sequences of the visible branches, the newest fiscal year first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="BranchId">Only the sequences of a branch.</param>
/// <param name="DocumentType">Only a document type.</param>
/// <param name="FiscalYear">Only a fiscal year.</param>
public sealed record ListSequencesQuery(GridRequest Grid, Guid? BranchId, string? DocumentType, int? FiscalYear) : IQuery<GridResult<SectionalSequenceDto>>;
