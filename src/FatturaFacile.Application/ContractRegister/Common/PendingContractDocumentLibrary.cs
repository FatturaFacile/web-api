// <copyright file="PendingContractDocumentLibrary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// The stand-in until the document management module is ported: no document exists in the library, so no contract has attachments, a
/// document cannot be attached and none can be detached. Replace the registration with the real library.
/// </summary>
public sealed class PendingContractDocumentLibrary : IContractDocumentLibrary
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContractDocumentDto>> ListAsync(string kind, Guid contractId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ContractDocumentDto>>([]);

    /// <inheritdoc/>
    public Task<ContractDocumentDto?> AttachAsync(string kind, Guid contractId, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult<ContractDocumentDto?>(null);

    /// <inheritdoc/>
    public Task<bool> DetachAsync(string kind, Guid contractId, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(false);
}
