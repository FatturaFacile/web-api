// <copyright file="DeleteContractTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Handles <see cref="DeleteContractTemplateCommand"/> (soft delete).
/// </summary>
/// <param name="book">The template book.</param>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteContractTemplateCommandHandler(ContractTemplateBook book, IRepository<ContractTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteContractTemplateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteContractTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteContractTemplateCommand command, CancellationToken cancellationToken)
    {
        var template = await book.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        templates.Remove(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
