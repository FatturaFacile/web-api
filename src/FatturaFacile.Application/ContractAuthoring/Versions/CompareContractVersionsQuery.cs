// <copyright file="CompareContractVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Compares two versions of the text of a contract line by line.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="From">The number of the older version.</param>
/// <param name="To">The number of the newer version.</param>
public sealed record CompareContractVersionsQuery(string Kind, Guid ContractId, int? From, int? To) : IQuery<ContractVersionDiffDto>;
