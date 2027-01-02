// <copyright file="CrmPartnerRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>The name of a partner.</summary>
/// <param name="Id">The partner.</param>
/// <param name="Name">The name.</param>
public sealed record CrmPartnerRefDto(Guid Id, string Name);
