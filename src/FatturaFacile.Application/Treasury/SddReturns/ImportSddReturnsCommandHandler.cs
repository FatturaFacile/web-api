// <copyright file="ImportSddReturnsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>
/// Handles <see cref="ImportSddReturnsCommand"/> (Laravel "SddReturnProcessor::import"): every rejected transaction of the report is
/// matched to its debit by the end-to-end identifier and recorded; a debit returned before is counted, an unknown one is listed.
/// </summary>
/// <param name="items">The debits.</param>
/// <param name="recorder">The return recorder.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportSddReturnsCommandHandler(IRepository<SddCollectionItem> items, SddReturnRecorder recorder, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<ImportSddReturnsCommand, SddReturnImportDto>
{
    /// <inheritdoc/>
    public Task<SddReturnImportDto> Handle(ImportSddReturnsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Pain002ReportDto Read(ImportSddReturnsCommand request)
    {
        var text = Encoding.UTF8.GetString(request.File!.Content.Span);
        try
        {
            return Pain002Reader.Parse(text);
        }
        catch (BusinessRuleViolationException exception)
        {
            throw SddReturnErrors.FileInvalid(exception.Message);
        }
    }

    private async Task<SddReturnImportDto> HandleCoreAsync(ImportSddReturnsCommand request, CancellationToken cancellationToken)
    {
        var report = Read(request);
        var date = request.ValueDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var fee = request.BankFee ?? 0m;
        var processed = 0;
        var already = 0;
        var unmatched = new List<string>();
        var recorded = new List<SddReturnEventDto>();
        foreach (var transaction in report.Transactions.Where(t => string.Equals(t.Outcome, Pain002Reader.Rejected, StringComparison.Ordinal) && t.EndToEndId is not null))
        {
            var endToEnd = transaction.EndToEndId!;
            var item = (await items.ListAsync(i => i.EndToEndId == endToEnd, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            if (item is null)
            {
                unmatched.Add(endToEnd);
                continue;
            }

            if (string.Equals(item.Status, SddCollectionItemStatuses.Returned, StringComparison.Ordinal))
            {
                already++;
                continue;
            }

            var row = await recorder.RecordAsync(item, transaction.ReasonCode ?? SddReturnRules.DefaultReason, description: null, fee, date, request.File!.FileName, cancellationToken).ConfigureAwait(false);
            recorded.Add(SddReturnEventDto.From(row));
            processed++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new SddReturnImportDto(processed, already, unmatched, recorded);
    }
}
