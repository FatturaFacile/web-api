// <copyright file="CrmTiersChangedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>The outcome of evaluating every partner.</summary>
/// <param name="Changed">The partners whose tier changed.</param>
public sealed record CrmTiersChangedDto(int Changed);
