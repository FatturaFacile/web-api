// <copyright file="DetachContractDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Documents;

/// <summary>
/// Handles <see cref="DetachContractDocumentCommand"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="library">The document library.</param>
public sealed class DetachContractDocumentCommandHandler(ContractRegisterBook book, IContractDocumentLibrary library)
    : IRequestHandler<DetachContractDocumentCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DetachContractDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DetachContractDocumentCommand command, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        var detached = await library.DetachAsync(command.Kind, contract.Id, command.DocumentId, cancellationToken).ConfigureAwait(false);
        return detached ? Unit.Value : throw ContractRegisterErrors.DocumentNotFound();
    }
}
