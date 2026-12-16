// <copyright file="AddCaseActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Handles <see cref="AddCaseActionCommand"/> (Laravel "CollectionCaseService::addAction").</summary>
/// <param name="cases">The cases.</param>
/// <param name="actions">The actions done on the cases.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="currentUser">The authenticated user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AddCaseActionCommandHandler(
    IRepository<CreditCollectionCase> cases,
    IRepository<CreditCollectionAction> actions,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<AddCaseActionCommand, CaseActionDto>
{
    /// <inheritdoc/>
    public Task<CaseActionDto> Handle(AddCaseActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CaseActionDto> HandleCoreAsync(AddCaseActionCommand command, CancellationToken cancellationToken)
    {
        var found = await cases.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.CaseNotFound();
        CollectionCaseEngine.EnsureOpen(found);
        var action = new CreditCollectionAction
        {
            CaseId = found.Id,
            ActionType = command.ActionType.Value!,
            Channel = command.Channel.Value,
            PerformedOn = command.PerformedOn.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false),
            PerformedBy = currentUser.UserId,
            FeeAmount = 0m,
            Outcome = command.Outcome.Value,
        };
        await actions.AddAsync(action, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CaseActionDto>(action);
    }
}
