// <copyright file="GetContractVersionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Shows one version of the text of a contract with its body.
/// </summary>
/// <param name="Id">The version.</param>
public sealed record GetContractVersionQuery(Guid Id) : IQuery<ContractDocumentVersionDto>;
