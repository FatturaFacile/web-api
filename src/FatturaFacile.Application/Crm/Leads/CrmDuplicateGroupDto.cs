// <copyright file="CrmDuplicateGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Records that share an identifier.</summary>
/// <param name="MatchedOn">The shared identifier.</param>
/// <param name="Records">The records.</param>
public sealed record CrmDuplicateGroupDto(string MatchedOn, IReadOnlyList<CrmDuplicateRecordDto> Records);
