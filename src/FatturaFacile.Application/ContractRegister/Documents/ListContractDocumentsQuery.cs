// <copyright file="ListContractDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Documents;

/// <summary>
/// Lists the documents of the document library attached to a contract.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record ListContractDocumentsQuery(string Kind, Guid ContractId) : IQuery<IReadOnlyList<ContractDocumentDto>>;
