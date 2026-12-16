// <copyright file="UpdateCaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Handles <see cref="UpdateCaseCommand"/> (Laravel "CollectionCaseService::update").</summary>
/// <param name="cases">The cases.</param>
/// <param name="collectors">The members of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class UpdateCaseCommandHandler(IRepository<CreditCollectionCase> cases, CollectorDirectory collectors, IUnitOfWork unitOfWork, CollectionCasePresenter presenter)
    : IRequestHandler<UpdateCaseCommand, CollectionCaseDto>
{
    /// <inheritdoc/>
    public Task<CollectionCaseDto> Handle(UpdateCaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollectionCaseDto> HandleCoreAsync(UpdateCaseCommand command, CancellationToken cancellationToken)
    {
        var found = await cases.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.CaseNotFound();
        await collectors.EnsureMemberAsync(command.CollectorId.Value, "collector_id", cancellationToken).ConfigureAwait(false);
        CollectionCaseEngine.EnsureOpen(found);
        found.Priority = command.Priority.Value ?? found.Priority;
        found.Notes = command.Notes.HasValue ? command.Notes.Value : found.Notes;
        found.CollectorId = command.CollectorId.HasValue ? command.CollectorId.Value : found.CollectorId;
        found.NextActionOn = command.NextActionOn.HasValue ? command.NextActionOn.Value : found.NextActionOn;
        cases.Update(found);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(found, cancellationToken).ConfigureAwait(false);
    }
}
