// <copyright file="RecordSddReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>Handles <see cref="RecordSddReturnCommand"/>.</summary>
/// <param name="items">The debits.</param>
/// <param name="recorder">The return recorder.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordSddReturnCommandHandler(IRepository<SddCollectionItem> items, SddReturnRecorder recorder, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordSddReturnCommand, SddReturnEventDto>
{
    /// <inheritdoc/>
    public Task<SddReturnEventDto> Handle(RecordSddReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddReturnEventDto> HandleCoreAsync(RecordSddReturnCommand request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.CollectionItemId!.Value, cancellationToken).ConfigureAwait(false) ?? throw SddReturnErrors.ItemNotFound();
        var date = request.ValueDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var row = await recorder.RecordAsync(item, request.ReasonCode!, request.Description, request.BankFee ?? 0m, date, fileName: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SddReturnEventDto.From(row);
    }
}
