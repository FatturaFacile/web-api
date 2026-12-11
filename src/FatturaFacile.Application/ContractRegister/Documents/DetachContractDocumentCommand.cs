// <copyright file="DetachContractDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Documents;

/// <summary>
/// Removes the attachment of a document; the document, its versions and its retention stay in the document library.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="DocumentId">The document.</param>
public sealed record DetachContractDocumentCommand(string Kind, Guid ContractId, Guid DocumentId) : ICommand<Unit>;
