// <copyright file="MpsReceiptsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>The receipts a release would hand over.</summary>
/// <param name="Buckets">The buckets.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Items">The items.</param>
public sealed record MpsReceiptsDto(int Buckets, decimal Quantity, int Items);
