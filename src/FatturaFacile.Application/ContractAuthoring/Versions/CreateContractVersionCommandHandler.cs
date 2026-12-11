// <copyright file="CreateContractVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Handles <see cref="CreateContractVersionCommand"/>.
/// </summary>
/// <param name="book">The numbered versions of the contract texts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateContractVersionCommandHandler(ContractVersionBook book, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateContractVersionCommand, ContractDocumentVersionDto>
{
    /// <inheritdoc/>
    public Task<ContractDocumentVersionDto> Handle(CreateContractVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractDocumentVersionDto> HandleCoreAsync(CreateContractVersionCommand command, CancellationToken cancellationToken)
    {
        var version = await book.AddAsync(new ContractVersionDraft(command.Kind, command.ContractId, command.Body!, command.Source ?? ContractDocumentVersion.EditSource, command.Notes), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentVersion(version);
    }
}
