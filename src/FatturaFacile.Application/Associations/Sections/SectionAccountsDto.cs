// <copyright file="SectionAccountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Sections;

/// <summary>The separate accounts of one section.</summary>
/// <param name="SectionId">The section.</param>
/// <param name="Code">Its code.</param>
/// <param name="Name">Its name.</param>
/// <param name="CostCenterId">The cost centre holding its postings.</param>
/// <param name="Revenues">The revenues.</param>
/// <param name="Costs">The costs.</param>
/// <param name="Result">Revenues less costs.</param>
public sealed record SectionAccountsDto(Guid SectionId, string Code, string Name, Guid CostCenterId, decimal Revenues, decimal Costs, decimal Result);
