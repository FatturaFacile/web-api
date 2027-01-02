// <copyright file="SelfBillingRuns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.SwissVat;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// The billing runs: preview (dry run), creation (the sources are claimed, one billing per source), generation (number
/// and files), issue (SDI transmission or publication to the supplier), cancellation and the scheduled generation.
/// </summary>
/// <param name="workshop">The records and services.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="context">The clock and unit of work.</param>
public sealed class SelfBillingRuns(SelfBillingRunWorkshop workshop, ITenantCalendar calendar, SupplierPortalContext context)
{
    /// <summary>The longest period of a run, so a mistyped date does not bill years of receipts at once.</summary>
    public const int MaxPeriodDays = 400;

    /// <summary>The SDI state while the channel is being called.</summary>
    private const string Sending = "SENDING";

    private static readonly TimeSpan SendingTimeout = TimeSpan.FromMinutes(10);

    /// <summary>What a run would bill. Nothing is written.</summary>
    /// <param name="input">The agreement, period and chosen sources.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dry run.</returns>
    public Task<SelfBillingRunPreviewDto> PreviewAsync(SelfBillingRunInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);

        return PreviewCoreAsync(input, cancellationToken);
    }

    /// <summary>Creates a draft run, and generates it at once when asked.</summary>
    /// <param name="input">The agreement, period and chosen sources.</param>
    /// <param name="trigger">MANUAL or SCHEDULED.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    public Task<SelfBillingRun> CreateAsync(SelfBillingRunInput input, string trigger, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);

        return CreateCoreAsync(input, trigger, cancellationToken);
    }

    /// <summary>Numbers the document and stores its files; with regenerate a generated run is rebuilt under the same number.</summary>
    /// <param name="id">The run.</param>
    /// <param name="regenerate">Whether the files are rebuilt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored run.</returns>
    public Task<SelfBillingRun> GenerateAsync(Guid id, bool regenerate, CancellationToken cancellationToken) =>
        GenerateCoreAsync(id, regenerate, cancellationToken);

    /// <summary>
    /// Issues a generated run. Italy: the FatturaPA file is handed to the SDI channel of the company, and the run is
    /// issued only when the channel accepts it. Switzerland: the document becomes visible to the supplier.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored run.</returns>
    public Task<SelfBillingRun> IssueAsync(Guid id, CancellationToken cancellationToken) =>
        IssueCoreAsync(id, cancellationToken);

    /// <summary>
    /// Cancels a run that the tax authority does not hold, and releases its sources. An Italian invoice SDI received can
    /// only be corrected with a credit note.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored run.</returns>
    public Task<SelfBillingRun> CancelAsync(Guid id, string reason, CancellationToken cancellationToken) =>
        CancelCoreAsync(id, reason, cancellationToken);

    /// <summary>Records what SDI answered about an issued Italian document.</summary>
    /// <param name="id">The run.</param>
    /// <param name="outcome">DELIVERED, ACCEPTED or REJECTED.</param>
    /// <param name="message">The reason of a rejection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored run.</returns>
    public Task<SelfBillingRun> RecordOutcomeAsync(Guid id, string outcome, string? message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(outcome);

        return RecordOutcomeCoreAsync(id, outcome, message, cancellationToken);
    }

    /// <summary>
    /// The scheduled run of a due agreement: everything unbilled up to today. An agreement with nothing to bill only moves
    /// its schedule forward.
    /// </summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="today">Today.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether a run was generated.</returns>
    public Task<bool> RunScheduledAsync(Guid agreementId, DateOnly today, CancellationToken cancellationToken) =>
        RunScheduledCoreAsync(agreementId, today, cancellationToken);

    private static void RequireSources(int found, int? chosen)
    {
        if (found == 0)
        {
            throw SelfBillingErrors.Rule("no_billable_sources", SelfBillingMessages.NoBillableSources);
        }

        if (chosen is not null && found != chosen)
        {
            throw SelfBillingErrors.Rule("source_already_billed", SelfBillingMessages.SourceAlreadyBilled);
        }
    }

    private static void RequirePeriod(DateOnly from, DateOnly to)
    {
        if (from > to)
        {
            throw SelfBillingErrors.Rule("period_invalid", SelfBillingMessages.PeriodInvalid);
        }

        if (to.DayNumber - from.DayNumber > MaxPeriodDays)
        {
            throw SelfBillingErrors.Rule("period_too_long", SelfBillingMessages.PeriodTooLong, ("days", MaxPeriodDays));
        }
    }

    private static RequestValidationException NotActive(SelfBillingAgreement agreement) =>
        SelfBillingErrors.Rule("agreement_not_active", SelfBillingMessages.AgreementNotActive, ("status", agreement.Status));

    private static void RequireBillable(SelfBillingAgreement agreement, DateOnly date)
    {
        if (!string.Equals(agreement.Status, SelfBillingVocabulary.Active, StringComparison.Ordinal))
        {
            throw NotActive(agreement);
        }

        if (date < agreement.EffectiveFrom || date > agreement.EffectiveTo)
        {
            throw SelfBillingErrors.Rule("agreement_outside_validity", SelfBillingMessages.AgreementOutsideValidity);
        }
    }

    private static void RequireRunStatus(SelfBillingRun run, string expected)
    {
        if (!string.Equals(run.Status, expected, StringComparison.Ordinal))
        {
            throw SelfBillingErrors.Rule("run_status_invalid", SelfBillingMessages.RunStatusInvalid, ("status", run.Status), (nameof(expected), expected));
        }
    }

    private async Task<SelfBillingRunPreviewDto> PreviewCoreAsync(SelfBillingRunInput input, CancellationToken cancellationToken)
    {
        var agreement = await workshop.Store.RequireAgreementAsync(input.AgreementId!.Value, cancellationToken).ConfigureAwait(false);
        var (from, to) = (input.PeriodFrom!.Value, input.PeriodTo!.Value);
        RequirePeriod(from, to);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        RequireBillable(agreement, today);
        var items = await CollectAsync(agreement, from, to, input.SourceIds, cancellationToken).ConfigureAwait(false);
        await RequireFiscallyCompleteAsync(agreement, today, items.Select(i => (i.VatRate, i.VatNature, i.Reference)), cancellationToken).ConfigureAwait(false);
        var totals = SelfBillingMath.Totals(items.Select(i => (i.VatRate, i.VatNature, i.NetAmount)), agreement.VatLegalReference);
        return new SelfBillingRunPreviewDto(agreement.Id, agreement.SupplierId, from, to, agreement.Currency, items.Count, [.. items.Select(SelfBillingMapper.Source)], SelfBillingMath.Text2(totals.Net), SelfBillingMath.Text2(totals.Tax), SelfBillingMath.Text2(totals.Gross), totals.Breakdown);
    }

    private async Task<SelfBillingRun> CreateCoreAsync(SelfBillingRunInput input, string trigger, CancellationToken cancellationToken)
    {
        var agreement = await workshop.Store.RequireAgreementAsync(input.AgreementId!.Value, cancellationToken).ConfigureAwait(false);
        var (from, to) = (input.PeriodFrom!.Value, input.PeriodTo!.Value);
        RequirePeriod(from, to);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        RequireBillable(agreement, today);

        var supplier = await workshop.Store.Suppliers.GetByIdAsync(agreement.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
        var party = await workshop.Parties.SupplierAsync(supplier, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(party.Country, agreement.FiscalRegime, StringComparison.Ordinal))
        {
            throw SelfBillingErrors.Rule("supplier_country_mismatch", SelfBillingMessages.SupplierCountryMismatch, ("regime", agreement.FiscalRegime), ("country", party.Country));
        }

        var items = await CollectAsync(agreement, from, to, input.SourceIds, cancellationToken).ConfigureAwait(false);
        await RequireFiscallyCompleteAsync(agreement, today, items.Select(i => (i.VatRate, i.VatNature, i.Reference)), cancellationToken).ConfigureAwait(false);
        var totals = SelfBillingMath.Totals(items.Select(i => (i.VatRate, i.VatNature, i.NetAmount)), agreement.VatLegalReference);
        var run = new SelfBillingRun
        {
            AgreementId = agreement.Id,
            SupplierId = agreement.SupplierId,
            Status = SelfBillingVocabulary.Draft,
            Trigger = trigger,
            FiscalRegime = agreement.FiscalRegime,
            DocumentType = agreement.DocumentType,
            SourceType = agreement.SourceType,
            PeriodFrom = from,
            PeriodTo = to,
            Currency = agreement.Currency,
            DocumentLanguage = SelfBillingParties.DocumentLanguage(agreement.DocumentLanguage, party, agreement.FiscalRegime),
            LineCount = items.Count,
            TotalNet = totals.Net,
            TotalTax = totals.Tax,
            TotalGross = totals.Gross,
            VatBreakdown = SelfBillingMapper.WriteVat(totals.Breakdown),
        };
        run.AssignTenant(agreement.TenantId);
        await workshop.Store.Runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        var position = 0;
        foreach (var item in items)
        {
            var line = new SelfBillingRunLine
            {
                RunId = run.Id,
                LineNumber = ++position,
                SourceKind = item.Kind,
                SourceId = item.SourceId,
                SourceHeaderId = item.HeaderId,
                SourceReference = item.Reference,
                Description = item.Description.Length > 500 ? item.Description[..500] : item.Description,
                Quantity = item.Quantity,
                Uom = item.Uom,
                UnitPrice = item.UnitPrice,
                NetAmount = item.NetAmount,
                VatRate = item.VatRate,
                VatNature = item.VatNature,
                PerformanceDate = item.PerformanceDate,
            };
            line.AssignTenant(agreement.TenantId);
            await workshop.Store.Lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            var link = new SelfBillingSourceLink { RunId = run.Id, SourceKind = item.Kind, SourceId = item.SourceId };
            link.AssignTenant(agreement.TenantId);
            await workshop.Store.Links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        }

        await workshop.History.RunAsync(run, "run_created", fromStatus: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["lines"] = items.Count, ["trigger"] = trigger }, cancellationToken).ConfigureAwait(false);
        try
        {
            _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            context.UnitOfWork.DiscardChanges();
            throw SelfBillingErrors.Rule("source_already_billed", SelfBillingMessages.SourceAlreadyBilled);
        }

        return input.Generate == true ? await GenerateAsync(run.Id, regenerate: false, cancellationToken).ConfigureAwait(false) : run;
    }

    private async Task<SelfBillingRun> GenerateCoreAsync(Guid id, bool regenerate, CancellationToken cancellationToken)
    {
        var run = await workshop.Store.RequireRunAsync(id, cancellationToken).ConfigureAwait(false);
        var expected = regenerate ? SelfBillingVocabulary.Generated : SelfBillingVocabulary.Draft;
        RequireRunStatus(run, expected);
        var agreement = await workshop.Store.RequireAgreementAsync(run.AgreementId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        RequireBillable(agreement, run.DocumentDate ?? today);
        var tenant = await TenantAsync(run, cancellationToken).ConfigureAwait(false);
        await AssignNumberAsync(run, agreement, tenant, today, cancellationToken).ConfigureAwait(false);

        var lines = (await workshop.Store.Lines.ListAsync(l => l.RunId == id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ToList();
        await RequireFiscallyCompleteAsync(agreement, run.DocumentDate!.Value, lines.Select(l => (l.VatRate, l.VatNature, l.SourceReference)), cancellationToken).ConfigureAwait(false);
        var record = await workshop.Store.Suppliers.GetByIdAsync(run.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
        var supplier = await workshop.Parties.SupplierAsync(record, cancellationToken).ConfigureAwait(false);
        var company = SelfBillingParties.Company(tenant);
        var statement = await workshop.Renderer.StatementAsync(agreement, supplier, company, run.DocumentLanguage ?? "it", cancellationToken).ConfigureAwait(false);
        var document = SelfBillingRenderer.Structured(run, agreement, lines, supplier, company, statement);
        string xml;
        if (string.Equals(run.FiscalRegime, SelfBillingVocabulary.Italy, StringComparison.Ordinal))
        {
            var italian = await workshop.Renderer.StatementAsync(agreement, supplier, company, "it", cancellationToken).ConfigureAwait(false);
            xml = SelfBillingFatturaPa.Build(run, agreement, lines, supplier, company, italian);
        }
        else
        {
            xml = SelfBillingRenderer.Xml(document);
        }

        var pdf = await workshop.Renderer.PdfAsync(run, agreement, lines, supplier, company, document, cancellationToken).ConfigureAwait(false);
        var storedXml = await workshop.Files.SaveAsync(run, "xml", Encoding.UTF8.GetBytes(xml), cancellationToken).ConfigureAwait(false);
        var storedPdf = await workshop.Files.SaveAsync(run, "pdf", pdf, cancellationToken).ConfigureAwait(false);
        var storedJson = await workshop.Files.SaveAsync(run, "json", Encoding.UTF8.GetBytes(SelfBillingRenderer.Json(document)), cancellationToken).ConfigureAwait(false);

        var transaction = await context.UnitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await workshop.Lock.LockAsync(run, cancellationToken).ConfigureAwait(false);
            RequireRunStatus(run, expected);
            run.Status = SelfBillingVocabulary.Generated;
            run.PaymentReference = document["payment"]?["reference"]?.ToString();
            (run.XmlPath, run.XmlSha256) = storedXml;
            (run.PdfPath, run.PdfSha256) = storedPdf;
            run.JsonPath = storedJson.Path;
            run.GeneratedAt = context.Now;
            run.GeneratedBy = context.UserId;
            run.GenerationCount++;
            run.SdiError = null;
            var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = run.DocumentNumber, ["xml_sha256"] = storedXml.Sha256 };
            await workshop.History.RunAsync(run, regenerate ? "run_regenerated" : "run_generated", expected, payload, cancellationToken).ConfigureAwait(false);
            _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return run;
    }

    private async Task<SelfBillingRun> IssueCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var run = await workshop.Store.RequireRunAsync(id, cancellationToken).ConfigureAwait(false);
        RequireRunStatus(run, SelfBillingVocabulary.Generated);
        var agreement = await workshop.Store.RequireAgreementAsync(run.AgreementId, cancellationToken).ConfigureAwait(false);
        if (agreement.Status is not (SelfBillingVocabulary.Active or SelfBillingVocabulary.Expired))
        {
            throw NotActive(agreement);
        }

        var italy = string.Equals(run.FiscalRegime, SelfBillingVocabulary.Italy, StringComparison.Ordinal);
        var identifier = italy ? await TransmitAsync(run, cancellationToken).ConfigureAwait(false) : null;

        run.Status = SelfBillingVocabulary.Issued;
        run.IssuedAt = context.Now;
        run.IssuedBy = context.UserId;
        run.SdiStatus = italy ? SelfBillingVocabulary.SdiSent : null;
        run.SdiSentAt = italy ? context.Now : null;
        run.SdiIdentifier = string.IsNullOrEmpty(identifier) ? null : identifier;
        run.SdiError = null;
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = run.DocumentNumber, ["sdi_file"] = run.SdiFileName };
        await workshop.History.RunAsync(run, "run_issued", SelfBillingVocabulary.Generated, payload, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return run;
    }

    private async Task<SelfBillingRun> CancelCoreAsync(Guid id, string reason, CancellationToken cancellationToken)
    {
        var run = await workshop.Store.RequireRunAsync(id, cancellationToken).ConfigureAwait(false);
        var agreement = await workshop.Store.RequireAgreementAsync(run.AgreementId, cancellationToken).ConfigureAwait(false);
        var transaction = await context.UnitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await workshop.Lock.LockAsync(agreement, cancellationToken).ConfigureAwait(false);
            await workshop.Lock.LockAsync(run, cancellationToken).ConfigureAwait(false);
            var from = run.Status;
            var italy = string.Equals(run.FiscalRegime, SelfBillingVocabulary.Italy, StringComparison.Ordinal);
            RequireCancellable(run, italy);

            // A number that reached the supplier (Swiss document) or SDI and was not rejected stays used, as a voided document.
            var reusable = !string.Equals(from, SelfBillingVocabulary.Issued, StringComparison.Ordinal) || (italy && (string.Equals(run.SdiStatus, SelfBillingVocabulary.SdiRejected, StringComparison.Ordinal) || string.Equals(run.SdiStatus, SelfBillingVocabulary.SdiFailed, StringComparison.Ordinal)));
            var number = run.DocumentNumber;
            var released = reusable && SelfBillingNumbering.Release(agreement, run);
            foreach (var link in await workshop.Store.Links.ListAsync(l => l.RunId == id, cancellationToken).ConfigureAwait(false))
            {
                workshop.Store.Links.Remove(link);
            }

            run.Status = SelfBillingVocabulary.Cancelled;
            run.CancelledAt = context.Now;
            run.CancelledBy = context.UserId;
            run.CancelReason = reason;
            if (released)
            {
                // The number went back to the series: the cancelled run no longer holds it, so the next document can use it.
                run.DocumentNumber = null;
                run.SequenceNumber = null;
            }

            var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["number_released"] = released };
            await workshop.History.RunAsync(run, "run_cancelled", from, payload, cancellationToken).ConfigureAwait(false);
            _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return run;
    }

    private async Task<SelfBillingRun> RecordOutcomeCoreAsync(Guid id, string outcome, string? message, CancellationToken cancellationToken)
    {
        var run = await workshop.Store.RequireRunAsync(id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(run.Status, SelfBillingVocabulary.Issued, StringComparison.Ordinal) || !string.Equals(run.FiscalRegime, SelfBillingVocabulary.Italy, StringComparison.Ordinal))
        {
            throw SelfBillingErrors.Rule("sdi_outcome_not_applicable", SelfBillingMessages.SdiOutcomeNotApplicable);
        }

        run.SdiStatus = outcome;
        run.SdiOutcomeAt = context.Now;
        run.SdiError = string.Equals(outcome, SelfBillingVocabulary.SdiRejected, StringComparison.Ordinal) ? message : null;
#pragma warning disable CA1308 // The history names the outcome in lower case.
        var action = "sdi_" + outcome.ToLowerInvariant();
#pragma warning restore CA1308
        await workshop.History.RunAsync(run, action, run.Status, new Dictionary<string, object?>(StringComparer.Ordinal) { ["file"] = run.SdiFileName }, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return run;
    }

    private async Task<bool> RunScheduledCoreAsync(Guid agreementId, DateOnly today, CancellationToken cancellationToken)
    {
        var agreement = await workshop.Store.RequireAgreementAsync(agreementId, cancellationToken).ConfigureAwait(false);
        var items = await workshop.Sources.UnbilledAsync(agreement, agreement.EffectiveFrom, today, sourceIds: null, cancellationToken).ConfigureAwait(false);
        if (items.Count > 0)
        {
            var input = new SelfBillingRunInput(agreementId, items.Min(i => i.PerformanceDate), items.Max(i => i.PerformanceDate), [.. items.Select(i => i.SourceId)], Generate: true);
            _ = await CreateAsync(input, SelfBillingVocabulary.Scheduled, cancellationToken).ConfigureAwait(false);
            agreement = await workshop.Store.RequireAgreementAsync(agreementId, cancellationToken).ConfigureAwait(false);
        }

        agreement.LastRunAt = context.Now;
        agreement.LastPeriodTo = today;
        agreement.NextRunOn = SelfBillingVocabulary.NextRunAfter(agreement.Frequency, today);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return items.Count > 0;
    }

    private bool IsSending(SelfBillingRun run) =>
        string.Equals(run.SdiStatus, Sending, StringComparison.Ordinal) && run.SdiSentAt > context.Now - SendingTimeout;

    private void RequireCancellable(SelfBillingRun run, bool italy)
    {
        if (string.Equals(run.Status, SelfBillingVocabulary.Cancelled, StringComparison.Ordinal))
        {
            throw SelfBillingErrors.Rule("run_already_cancelled", SelfBillingMessages.RunAlreadyCancelled);
        }

        var held = string.Equals(run.Status, SelfBillingVocabulary.Issued, StringComparison.Ordinal) && italy && SelfBillingVocabulary.SdiLockedStates.Contains(run.SdiStatus, StringComparer.Ordinal);
        if (IsSending(run) || held)
        {
            throw SelfBillingErrors.Rule("cancel_after_sdi", SelfBillingMessages.CancelAfterSdi);
        }
    }

    private async Task<IReadOnlyList<SelfBillingSourceItem>> CollectAsync(SelfBillingAgreement agreement, DateOnly from, DateOnly to, IReadOnlyList<Guid>? sourceIds, CancellationToken cancellationToken)
    {
        var items = await workshop.Sources.UnbilledAsync(agreement, from, to, sourceIds, cancellationToken).ConfigureAwait(false);
        RequireSources(items.Count, sourceIds?.Count);
        return items;
    }

    private async Task RequireFiscallyCompleteAsync(SelfBillingAgreement agreement, DateOnly date, IEnumerable<(decimal Rate, string? Nature, string? Reference)> lines, CancellationToken cancellationToken)
    {
        // Italy: every line without VAT states its nature. Switzerland: every rate is statutory or configured by the company.
        if (!string.Equals(agreement.FiscalRegime, SelfBillingVocabulary.Switzerland, StringComparison.Ordinal))
        {
            foreach (var (rate, nature, reference) in lines)
            {
                if (rate == 0m && string.IsNullOrEmpty(nature))
                {
                    throw SelfBillingErrors.Rule("vat_nature_missing", SelfBillingMessages.VatNatureMissing, ("line", reference));
                }
            }

            return;
        }

        var statutory = SwissVatRateSchedule.ForDate(date);
        var codes = await workshop.SwissCodes
            .ListAsync(c => c.IsActive && c.EffectiveFrom <= date && (c.EffectiveTo == null || c.EffectiveTo >= date), cancellationToken)
            .ConfigureAwait(false);
        var allowed = codes.Select(c => c.RatePercent)
            .Append(statutory.StandardRate)
            .Append(statutory.ReducedRate)
            .Append(statutory.AccommodationRate)
            .Append(0m)
            .ToHashSet();
        foreach (var (rate, _, reference) in lines)
        {
            if (!allowed.Contains(rate))
            {
                throw SelfBillingErrors.Rule("vat_rate_not_configured", SelfBillingMessages.VatRateNotConfigured, ("rate", SelfBillingMath.Text2(rate)), (nameof(reference), reference));
            }
        }
    }

    private async Task<string?> TransmitAsync(SelfBillingRun run, CancellationToken cancellationToken)
    {
        // Hands the file to the channel; the run stays generated when the channel refuses it.
        var xml = await workshop.Files.ReadAsync(run.XmlPath, cancellationToken).ConfigureAwait(false);
        if (xml is null || run.SdiFileName is null)
        {
            throw SelfBillingErrors.Rule("artifact_missing", SelfBillingMessages.ArtifactMissing);
        }

        var tenant = await TenantAsync(run, cancellationToken).ConfigureAwait(false);
        await ClaimSendingAsync(run, cancellationToken).ConfigureAwait(false);
        SdiSendResult result;
        try
        {
            result = await workshop.Gateway.SendAsync(tenant, run.SdiFileName, Encoding.UTF8.GetString(xml), cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException failure)
        {
            result = new SdiSendResult(string.Empty, Identifier: null, failure.Message);
        }

        if (result.Accepted)
        {
            return result.Identifier;
        }

        var error = result.Error ?? "The SDI channel refused the file.";
        run.SdiStatus = SelfBillingVocabulary.SdiFailed;
        run.SdiError = error.Length > 1000 ? error[..1000] : error;
        await workshop.History.RunAsync(run, "sdi_failed", run.Status, new Dictionary<string, object?>(StringComparer.Ordinal) { ["file"] = run.SdiFileName }, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        throw SelfBillingErrors.Rule("sdi_transmission_failed", SelfBillingMessages.SdiTransmissionFailed, ("error", error));
    }

    private async Task<Tenant> TenantAsync(SelfBillingRun run, CancellationToken cancellationToken) =>
        await workshop.Store.Tenants.GetByIdAsync(run.TenantId!.Value, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("company");

    private async Task AssignNumberAsync(SelfBillingRun run, SelfBillingAgreement agreement, Tenant tenant, DateOnly today, CancellationToken cancellationToken)
    {
        // A run that has a number keeps it, so generating again never consumes the series.
        if (run.DocumentNumber is not null)
        {
            return;
        }

        var transaction = await context.UnitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await workshop.Lock.LockAsync(agreement, cancellationToken).ConfigureAwait(false);
            await workshop.Lock.LockAsync(run, cancellationToken).ConfigureAwait(false);
            if (run.DocumentNumber is null)
            {
                var (number, year, sequence) = SelfBillingNumbering.Reserve(agreement, today);
                run.DocumentNumber = number;
                run.DocumentDate = today;
                run.SequenceYear = year;
                run.SequenceNumber = sequence;
                run.PaymentDueDate = today.AddDays(agreement.PaymentTermsDays);
                if (string.Equals(run.FiscalRegime, SelfBillingVocabulary.Italy, StringComparison.Ordinal))
                {
                    await workshop.Progressive.LockAsync(tenant.Id, cancellationToken).ConfigureAwait(false);
                    var counter = await workshop.Progressive.NextAsync(tenant.Id, cancellationToken).ConfigureAwait(false);
                    run.SdiFileName = SdiFileNames.ForInvoice(tenant, counter);
                    run.SdiProgressive = SdiFileNames.ProgressiveOf(run.SdiFileName);
                }

                _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ClaimSendingAsync(SelfBillingRun run, CancellationToken cancellationToken)
    {
        // Claims the run before the channel is called, so that two requests cannot send it twice.
        var transaction = await context.UnitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await workshop.Lock.LockAsync(run, cancellationToken).ConfigureAwait(false);
            RequireRunStatus(run, SelfBillingVocabulary.Generated);
            if (IsSending(run))
            {
                throw SelfBillingErrors.Rule("sdi_transmission_pending", SelfBillingMessages.SdiTransmissionPending);
            }

            run.SdiStatus = Sending;
            run.SdiSentAt = context.Now;
            _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
