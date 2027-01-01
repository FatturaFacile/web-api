// <copyright file="ProposalOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The order of a change proposal.</summary>
/// <param name="Id">The order.</param>
/// <param name="OrderNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="Currency">The currency.</param>
public sealed record ProposalOrderDto(Guid Id, string OrderNumber, string Status, string Currency);
