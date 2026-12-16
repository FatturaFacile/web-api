// <copyright file="CreatePromiseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>
/// Handles <see cref="CreatePromiseCommand"/> (Laravel "PromiseToPayService::create"): one promise is pending per case, for
/// today or later and for no more than what is outstanding.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="promises">The promises to pay.</param>
/// <param name="engine">The case engine.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="currentUser">The authenticated user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreatePromiseCommandHandler(
    IRepository<CreditCollectionCase> cases,
    IRepository<CreditPromiseToPay> promises,
    CollectionCaseEngine engine,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreatePromiseCommand, PromiseToPayDto>
{
    /// <inheritdoc/>
    public Task<PromiseToPayDto> Handle(CreatePromiseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PromiseToPayDto> HandleCoreAsync(CreatePromiseCommand command, CancellationToken cancellationToken)
    {
        var found = await cases.GetByIdAsync(command.CaseId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.CaseUnknown();
        CollectionCaseEngine.EnsureOpen(found, "case_id");
        var caseId = found.Id;
        if (await promises.AnyAsync(p => p.CaseId == caseId && p.Status == CreditPromiseStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.PromisePendingExists();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var promisedOn = command.PromisedOn.Value!.Value;
        if (promisedOn < today)
        {
            throw CreditManagementErrors.PromisePastDate();
        }

        var amount = ReceivablesMath.Round(command.PromisedAmount.Value!.Value);
        if (amount > found.OutstandingAmount)
        {
            throw CreditManagementErrors.PromiseAmountExceeds(found.OutstandingAmount.ToString("0.00", CultureInfo.InvariantCulture));
        }

        var promise = new CreditPromiseToPay
        {
            CaseId = found.Id,
            PromisedAmount = amount,
            PromisedOn = promisedOn,
            Status = CreditPromiseStatuses.Pending,
            RecordedBy = currentUser.UserId,
            Notes = command.Notes.Value,
        };
        await promises.AddAsync(promise, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await engine.SettleAsync(found, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PromiseToPayDto>(promise);
    }
}
