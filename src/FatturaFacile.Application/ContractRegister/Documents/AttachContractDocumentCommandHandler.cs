// <copyright file="AttachContractDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Documents;

/// <summary>
/// Handles <see cref="AttachContractDocumentCommand"/>: a document the library does not know answers 422.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="library">The document library.</param>
public sealed class AttachContractDocumentCommandHandler(ContractRegisterBook book, IContractDocumentLibrary library)
    : IRequestHandler<AttachContractDocumentCommand, ContractDocumentDto>
{
    /// <inheritdoc/>
    public Task<ContractDocumentDto> Handle(AttachContractDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractDocumentDto> HandleCoreAsync(AttachContractDocumentCommand command, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        return await library.AttachAsync(command.Kind, contract.Id, command.DocumentId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw ContractRegisterErrors.DocumentInvalid();
    }
}
