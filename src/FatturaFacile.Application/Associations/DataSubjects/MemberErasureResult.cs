// <copyright file="MemberErasureResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>The report of an erasure and the files to delete once it is committed.</summary>
/// <param name="Report">The report.</param>
/// <param name="Files">The storage paths of the erased files.</param>
public sealed record MemberErasureResult(ErasureReportDto Report, IReadOnlyList<string> Files);
