// <copyright file="RecordCorrispettiviCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.ItalianVat.Bridge;

/// <summary>
/// Handles <see cref="RecordCorrispettiviCommand"/> (Laravel "VatRegisterBridgeService::recordCorrispettivi"): one line per day,
/// rate and nature, identified by its source, so a second run adds nothing. A group that cannot be recorded is reported in the
/// result and left out.
/// </summary>
/// <param name="days">The corrispettivi repository.</param>
/// <param name="provider">The sectional provider.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="store">The register store.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed class RecordCorrispettiviCommandHandler(
    IRepository<DailyCorrispettivo> days,
    ItalianVatSectionProvider provider,
    ItalianVatRegisterRecorder recorder,
    IItalianVatRegisterStore store,
    IUnitOfWork unitOfWork,
    ILogger<RecordCorrispettiviCommandHandler> logger) : IRequestHandler<RecordCorrispettiviCommand, ItalianVatBridgeResultDto>
{
    private const string RecordFailedCode = "record_failed";

    /// <inheritdoc/>
    public Task<ItalianVatBridgeResultDto> Handle(RecordCorrispettiviCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatBridgeResultDto> HandleCoreAsync(RecordCorrispettiviCommand command, CancellationToken cancellationToken)
    {
        var from = command.From!.Value;
        var to = command.To!.Value;
        var found = await days.ListAsync(d => d.BusinessDate >= from && d.BusinessDate <= to, cancellationToken).ConfigureAwait(false);
        var recorded = 0;
        var existing = 0;
        List<ItalianVatBridgeSkipDto> skipped = [];
        foreach (var day in found.Where(d => d.TotalNet > 0m).OrderBy(d => d.BusinessDate).ThenBy(d => d.TaxRate))
        {
            var section = await ReceiptsSectionAsync(cancellationToken).ConfigureAwait(false);
            var rate = ItalianVatMoney.Round2(day.TaxRate);
            var nature = rate == 0m && day.VatNature.Length > 0 ? day.VatNature : null;
            var lines = await store.EntriesOfSourceAsync(ItalianVatVocabulary.SourceCorrispettivo, day.Id, cancellationToken).ConfigureAwait(false);
            if (lines.Any(l => l.VatRate == rate && string.Equals(l.VatNature, nature, StringComparison.Ordinal)))
            {
                existing++;
                continue;
            }

            var failure = rate == 0m && nature is null
                ? ItalianVatRefusals.VatNatureRequired[ItalianVatRefusals.CodePrefix.Length..]
                : await TryRecordAsync(section, day, rate, nature, cancellationToken).ConfigureAwait(false);
            if (failure is null)
            {
                recorded++;
                continue;
            }

            var parameters = new ItalianVatBridgeSkipParametersDto(ItalianVatVocabulary.SourceCorrispettivo, day.Id, ItalianVatMoney.Text(rate));
            skipped.Add(new ItalianVatBridgeSkipDto(failure, parameters));
        }

        return new ItalianVatBridgeResultDto(recorded, existing, skipped);
    }

    private async Task<ItalianVatSection> ReceiptsSectionAsync(CancellationToken cancellationToken)
    {
        var sections = await provider.ListAsync(ItalianVatVocabulary.Receipts, cancellationToken).ConfigureAwait(false);
        return sections.FirstOrDefault(s => s.IsActive) ?? throw ItalianVatRefusals.SectionMissing();
    }

    private async Task<string?> TryRecordAsync(ItalianVatSection section, DailyCorrispettivo day, decimal rate, string? nature, CancellationToken cancellationToken)
    {
        var number = "COR-" + day.BusinessDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var document = new ItalianVatDocumentDetails(
            section.DocumentKind ?? string.Empty,
            day.BusinessDate,
            number,
            SourceType: ItalianVatVocabulary.SourceCorrispettivo,
            SourceId: day.Id);
        var input = new ItalianVatRegisterInput(day.BusinessDate, Math.Abs(ItalianVatMoney.Round2(day.TotalNet)), document)
        {
            VatRate = rate,
            VatAmount = day.TotalTax,
            VatNature = nature,
        };
        try
        {
            var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            await using (transaction.ConfigureAwait(false))
            {
                _ = await recorder.RecordAsync(section, input, cancellationToken).ConfigureAwait(false);
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            }

            return null;
        }
        catch (DomainException refusal) when (refusal.Code.StartsWith(ItalianVatRefusals.CodePrefix, StringComparison.Ordinal))
        {
            return refusal.Code[ItalianVatRefusals.CodePrefix.Length..];
        }
        catch (UniqueConstraintViolationException exception)
        {
            ItalianVatBridgeLog.RecordFailed(logger, day.Id, exception);
            return RecordFailedCode;
        }
    }
}
