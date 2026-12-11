// <copyright file="UpdateRegisterContractTermsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Handles <see cref="UpdateRegisterContractTermsCommand"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRegisterContractTermsCommandHandler(ContractRegisterBook book, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRegisterContractTermsCommand, RegisterContractDto>
{
    /// <inheritdoc/>
    public Task<RegisterContractDto> Handle(UpdateRegisterContractTermsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RegisterContractDto> HandleCoreAsync(UpdateRegisterContractTermsCommand command, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        contract.SetRenewalTerms(
            command.AutoRenew.HasValue ? command.AutoRenew.Value ?? contract.AutoRenew : contract.AutoRenew,
            command.NoticePeriodDays.HasValue ? command.NoticePeriodDays.Value : contract.NoticePeriodDays,
            command.RenewalTermMonths.HasValue ? command.RenewalTermMonths.Value : contract.RenewalTermMonths,
            command.AlertDaysBefore.HasValue ? command.AlertDaysBefore.Value ?? contract.AlertDaysBefore : contract.AlertDaysBefore);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentContract(contract, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
