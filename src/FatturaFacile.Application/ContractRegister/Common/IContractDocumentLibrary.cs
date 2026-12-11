// <copyright file="IContractDocumentLibrary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// The port to the document management module, which owns the files, their versions, retention and audit trail (Laravel "DocumentLibrary"):
/// a contract only lists, links and unlinks documents. The document management module is not ported yet, see
/// <see cref="PendingContractDocumentLibrary"/>.
/// </summary>
public interface IContractDocumentLibrary
{
    /// <summary>Lists the documents attached to a contract that the caller may see.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents, newest first.</returns>
    public Task<IReadOnlyList<ContractDocumentDto>> ListAsync(string kind, Guid contractId, CancellationToken cancellationToken);

    /// <summary>Attaches a document to a contract; attaching twice changes nothing.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, or null when the library does not know it or the caller cannot see it.</returns>
    public Task<ContractDocumentDto?> AttachAsync(string kind, Guid contractId, Guid documentId, CancellationToken cancellationToken);

    /// <summary>Removes the attachment of a document; the document itself stays in the library.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the document was attached and is detached now.</returns>
    public Task<bool> DetachAsync(string kind, Guid contractId, Guid documentId, CancellationToken cancellationToken);
}
