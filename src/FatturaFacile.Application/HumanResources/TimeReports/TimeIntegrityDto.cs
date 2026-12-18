// <copyright file="TimeIntegrityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The outcome of the check of the hash chain of the working time history.</summary>
/// <param name="Verified">Whether every entry matches its hash and its predecessor.</param>
/// <param name="EntriesChecked">The entries found correct before the end or the first broken entry.</param>
/// <param name="BrokenAtId">The first entry that does not match, or null.</param>
public sealed record TimeIntegrityDto(bool Verified, int EntriesChecked, Guid? BrokenAtId);
