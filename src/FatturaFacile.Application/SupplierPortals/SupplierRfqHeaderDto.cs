// <copyright file="SupplierRfqHeaderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The request of a comparison.</summary>
/// <param name="Id">The request.</param>
/// <param name="RfqNumber">The number.</param>
/// <param name="Title">The title.</param>
/// <param name="Status">The status.</param>
/// <param name="ResponseDeadline">The deadline.</param>
/// <param name="IsOpen">Whether bids are still accepted.</param>
/// <param name="Currency">The currency.</param>
public sealed record SupplierRfqHeaderDto(Guid Id, string RfqNumber, string Title, string Status, DateOnly ResponseDeadline, bool IsOpen, string Currency);
