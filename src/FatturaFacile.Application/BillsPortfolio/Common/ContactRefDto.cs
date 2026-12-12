// <copyright file="ContactRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>A contact of an effect.</summary>
/// <param name="Id">The contact.</param>
/// <param name="Name">The display name.</param>
public sealed record ContactRefDto(Guid Id, string Name);
