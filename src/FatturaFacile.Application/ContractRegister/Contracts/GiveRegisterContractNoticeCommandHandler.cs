// <copyright file="GiveRegisterContractNoticeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Handles <see cref="GiveRegisterContractNoticeCommand"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GiveRegisterContractNoticeCommandHandler(ContractRegisterBook book, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<GiveRegisterContractNoticeCommand, RegisterContractDto>
{
    /// <inheritdoc/>
    public Task<RegisterContractDto> Handle(GiveRegisterContractNoticeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RegisterContractDto> HandleCoreAsync(GiveRegisterContractNoticeCommand command, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var givenAt = command.NoticeGivenAt.Value is { } day ? day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) : DateTime.UtcNow;
        contract.RecordNotice(givenAt);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentContract(contract, today);
    }
}
