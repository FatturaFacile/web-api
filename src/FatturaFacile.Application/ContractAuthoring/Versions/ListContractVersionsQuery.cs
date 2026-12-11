// <copyright file="ListContractVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Lists the versions of the text of a contract, the newest first, with the number of open review comments.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListContractVersionsQuery(string Kind, Guid ContractId, GridRequest Grid) : IQuery<GridResult<ContractDocumentVersionDto>>;
