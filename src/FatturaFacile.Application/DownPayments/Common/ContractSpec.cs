// <copyright file="ContractSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The contract a chain is built from when its source is a contract stated in the request.
/// </summary>
/// <param name="CustomerId">The customer (required).</param>
/// <param name="Number">The number of the contract (at most 60 characters).</param>
/// <param name="Currency">The currency (three letters; EUR when absent).</param>
/// <param name="Lines">The supply (required, at least one line).</param>
public sealed record ContractSpec(
    Optional<Guid?> CustomerId,
    Optional<string?> Number,
    Optional<string?> Currency,
    Optional<IReadOnlyList<ContractLineSpec>?> Lines);
