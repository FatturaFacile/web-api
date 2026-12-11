// <copyright file="VoucherPartyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// The supplier or the warehouse on a goods receipt voucher.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
public sealed record VoucherPartyDto(Guid Id, string? Code, string? Name);
