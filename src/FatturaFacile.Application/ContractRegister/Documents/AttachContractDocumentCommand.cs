// <copyright file="AttachContractDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Documents;

/// <summary>
/// Attaches a document of the document library to a contract (upload it there first). Attaching twice changes nothing.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="DocumentId">The document.</param>
public sealed record AttachContractDocumentCommand(string Kind, Guid ContractId, Optional<Guid?> DocumentId) : ICommand<ContractDocumentDto>;
