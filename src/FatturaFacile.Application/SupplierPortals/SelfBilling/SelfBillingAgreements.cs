// <copyright file="SelfBillingAgreements.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// The life of an agreement. Approval is maker-checker: who wrote or submitted an agreement never approves or rejects it,
/// and an agreement is not approved before the acceptance of the supplier is on file. Only an active agreement bills.
/// </summary>
/// <param name="store">The records.</param>
/// <param name="history">The history.</param>
/// <param name="files">The signed documents.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="context">The clock and unit of work.</param>
public sealed class SelfBillingAgreements(
    SelfBillingStore store,
    SelfBillingHistory history,
    SelfBillingFiles files,
    ITenantCalendar calendar,
    SupplierPortalContext context)
{
    private const int DefaultPadding = 4;

    private const int DefaultTermsDays = 30;

    private static readonly string[] Overlapping = [SelfBillingVocabulary.PendingApproval, SelfBillingVocabulary.Active, SelfBillingVocabulary.Suspended];

    /// <summary>Creates an agreement, or replaces a draft.</summary>
    /// <param name="id">The draft to replace.</param>
    /// <param name="input">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored agreement.</returns>
    public Task<SelfBillingAgreement> SaveAsync(Guid? id, SelfBillingAgreementInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);

        return SaveCoreAsync(id, input, cancellationToken);
    }

    /// <summary>Removes a draft without runs.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        DeleteCoreAsync(id, cancellationToken);

    /// <summary>Takes a step: submit, approve, reject, suspend, resume or terminate.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="step">The step.</param>
    /// <param name="reason">Why, for reject, suspend and terminate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored agreement.</returns>
    public Task<SelfBillingAgreement> ActAsync(Guid id, string step, string? reason, CancellationToken cancellationToken) =>
        ActCoreAsync(id, step, reason, cancellationToken);

    /// <summary>Records the signature handed over on paper or by mail.</summary>
    /// <param name="command">The evidence.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement.</returns>
    public Task<SelfBillingAgreement> RecordAcceptanceAsync(RecordSelfBillingAcceptanceCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        return RecordAcceptanceCoreAsync(command, cancellationToken);
    }

    /// <summary>The supplier accepts on its portal: the moment, address and portal user are the evidence.</summary>
    /// <param name="agreement">The tracked agreement of the supplier.</param>
    /// <param name="identity">The signed-in supplier.</param>
    /// <param name="client">The origin of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AcceptElectronicallyAsync(SelfBillingAgreement agreement, SupplierPortalIdentity identity, SupplierPortalClient client, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(client);

        return AcceptElectronicallyCoreAsync(agreement, identity, client, cancellationToken);
    }

    /// <summary>Marks the active agreements whose validity ended as expired.</summary>
    /// <param name="today">Today.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many.</returns>
    public async Task<int> ExpireDueAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var due = await store.Agreements.ListAsync(a => a.Status == SelfBillingVocabulary.Active && a.EffectiveTo != null && a.EffectiveTo < today, cancellationToken).ConfigureAwait(false);
        foreach (var agreement in due)
        {
            agreement.Status = SelfBillingVocabulary.Expired;
            agreement.NextRunOn = null;
            store.Agreements.Update(agreement);
            await history.AgreementAsync(agreement, "agreement_expired", SelfBillingVocabulary.Active, payload: null, SelfBillingVocabulary.SystemActor, cancellationToken).ConfigureAwait(false);
        }

        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return due.Count;
    }

    private static void Apply(SelfBillingAgreement agreement, SelfBillingAgreementInput input, Guid supplierId)
    {
        var italy = string.Equals(input.FiscalRegime, SelfBillingVocabulary.Italy, StringComparison.Ordinal);
        agreement.SupplierId = supplierId;
        agreement.AgreementNumber = Clean(input.AgreementNumber) ?? agreement.AgreementNumber;
        agreement.FiscalRegime = input.FiscalRegime!;
        agreement.DocumentType = italy ? input.DocumentType ?? "TD01" : null;
        agreement.SourceType = input.SourceType!;
        agreement.Frequency = input.Frequency!;
        agreement.EffectiveFrom = input.EffectiveFrom!.Value;
        agreement.EffectiveTo = input.EffectiveTo;
        agreement.SeriesPrefix = input.SeriesPrefix!;
        agreement.SeriesNextNumber = input.SeriesStartNumber ?? agreement.SeriesNextNumber;
        agreement.SeriesYearlyReset = input.SeriesYearlyReset ?? agreement.SeriesYearlyReset;
        agreement.SeriesPadding = input.SeriesPadding ?? agreement.SeriesPadding;
        agreement.Currency = input.Currency!.ToUpperInvariant();
        agreement.DocumentLanguage = Clean(input.DocumentLanguage);
        agreement.SupplierFiscalRegime = Clean(input.SupplierFiscalRegime);
        agreement.DefaultVatRate = input.DefaultVatRate;
        agreement.DefaultVatNature = Clean(input.DefaultVatNature);
        agreement.VatLegalReference = Clean(input.VatLegalReference);
        agreement.PaymentTermsDays = input.PaymentTermsDays ?? agreement.PaymentTermsDays;
        agreement.PaymentTermsCode = Clean(input.PaymentTermsCode);
        agreement.Notes = Clean(input.Notes);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void RequireStatus(SelfBillingAgreement agreement, string code, string message, params string[] allowed)
    {
        if (!allowed.Contains(agreement.Status, StringComparer.Ordinal))
        {
            throw SelfBillingErrors.Rule(code, message, ("status", agreement.Status));
        }
    }

    private static void Move(SelfBillingAgreement agreement, string from, string to)
    {
        // The wanted starting status is checked too: resuming must never activate an agreement that was never approved.
        if (!string.Equals(agreement.Status, from, StringComparison.Ordinal) || !SelfBillingVocabulary.CanTransition(from, to))
        {
            throw SelfBillingErrors.Rule("transition_invalid", SelfBillingMessages.TransitionInvalid, (nameof(from), agreement.Status), (nameof(to), to));
        }

        agreement.Status = to;
    }

    private static string Suspend(SelfBillingAgreement agreement, string? reason)
    {
        Move(agreement, SelfBillingVocabulary.Active, SelfBillingVocabulary.Suspended);
        agreement.StatusReason = reason;
        return "agreement_suspended";
    }

    private static string Resume(SelfBillingAgreement agreement, DateOnly today)
    {
        if (agreement.EffectiveTo < today)
        {
            throw SelfBillingErrors.Rule("agreement_outside_validity", SelfBillingMessages.AgreementOutsideValidity);
        }

        Move(agreement, SelfBillingVocabulary.Suspended, SelfBillingVocabulary.Active);
        agreement.StatusReason = null;
        return "agreement_resumed";
    }

    private static string Terminate(SelfBillingAgreement agreement, string? reason)
    {
        var from = string.Equals(agreement.Status, SelfBillingVocabulary.Suspended, StringComparison.Ordinal) ? SelfBillingVocabulary.Suspended : SelfBillingVocabulary.Active;
        Move(agreement, from, SelfBillingVocabulary.Terminated);
        agreement.StatusReason = reason;
        agreement.NextRunOn = null;
        return "agreement_terminated";
    }

    private async Task<SelfBillingAgreement> SaveCoreAsync(Guid? id, SelfBillingAgreementInput input, CancellationToken cancellationToken)
    {
        var agreement = id is { } existing ? await store.RequireAgreementAsync(existing, cancellationToken).ConfigureAwait(false) : null;
        if (agreement is not null)
        {
            RequireStatus(agreement, "agreement_not_editable", "The agreement is {status}: only a draft can change.", SelfBillingVocabulary.Draft);
        }

        var supplier = await store.Suppliers.GetByIdAsync(input.SupplierId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw SupplierPortalErrors.Missing("supplier");
        var created = agreement is null;
        agreement ??= new SelfBillingAgreement
        {
            Status = SelfBillingVocabulary.Draft,
            AgreementNumber = "SBA-" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant(),
            SeriesNextNumber = 1,
            SeriesYearlyReset = true,
            SeriesPadding = DefaultPadding,
            PaymentTermsDays = DefaultTermsDays,
        };
        agreement.AssignTenant(supplier.TenantId);
        Apply(agreement, input, supplier.Id);

        var ownId = agreement.Id;
        var number = agreement.AgreementNumber;
        var prefix = agreement.SeriesPrefix;
        if (await store.Agreements.AnyAsync(a => a.Id != ownId && a.AgreementNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw SelfBillingErrors.Rule("agreement_number_taken", SelfBillingMessages.AgreementNumberTaken);
        }

        if (await store.Agreements.AnyAsync(a => a.Id != ownId && a.SeriesPrefix == prefix, cancellationToken).ConfigureAwait(false))
        {
            throw SelfBillingErrors.Rule("series_prefix_taken", SelfBillingMessages.SeriesPrefixTaken);
        }

        await RequireNoOverlapAsync(agreement, cancellationToken).ConfigureAwait(false);
        if (created)
        {
            await store.Agreements.AddAsync(agreement, cancellationToken).ConfigureAwait(false);
        }

        await history.AgreementAsync(agreement, created ? "agreement_created" : "agreement_updated", created ? null : agreement.Status, payload: null, SelfBillingVocabulary.UserActor, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return agreement;
    }

    private async Task DeleteCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await store.RequireAgreementAsync(id, cancellationToken).ConfigureAwait(false);
        RequireStatus(agreement, "agreement_not_editable", "The agreement is {status}: only a draft can change.", SelfBillingVocabulary.Draft);
        if (await store.Runs.AnyAsync(r => r.AgreementId == id, cancellationToken).ConfigureAwait(false))
        {
            throw SelfBillingErrors.Rule("agreement_has_runs", SelfBillingMessages.AgreementHasRuns);
        }

        await history.AgreementAsync(agreement, "agreement_deleted", agreement.Status, payload: null, SelfBillingVocabulary.UserActor, cancellationToken).ConfigureAwait(false);
        store.Agreements.Remove(agreement);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<SelfBillingAgreement> ActCoreAsync(Guid id, string step, string? reason, CancellationToken cancellationToken)
    {
        var agreement = await store.RequireAgreementAsync(id, cancellationToken).ConfigureAwait(false);
        var from = agreement.Status;
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var action = step switch
        {
            "submit" => Submit(agreement),
            "approve" => await ApproveAsync(agreement, today, cancellationToken).ConfigureAwait(false),
            "reject" => Reject(agreement, reason),
            "suspend" => Suspend(agreement, reason),
            "resume" => Resume(agreement, today),
            "terminate" => Terminate(agreement, reason),
            _ => throw SelfBillingErrors.Rule("transition_invalid", SelfBillingMessages.TransitionInvalid, ("from", from), ("to", step)),
        };
        await history.AgreementAsync(agreement, action, from, payload: null, SelfBillingVocabulary.UserActor, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return agreement;
    }

    private async Task<SelfBillingAgreement> RecordAcceptanceCoreAsync(RecordSelfBillingAcceptanceCommand command, CancellationToken cancellationToken)
    {
        var agreement = await store.RequireAgreementAsync(command.Id, cancellationToken).ConfigureAwait(false);
        RequireStatus(agreement, "agreement_not_editable", "The agreement is {status}: only a draft can change.", SelfBillingVocabulary.Draft, SelfBillingVocabulary.PendingApproval);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (command.SignedOn > today)
        {
            throw SelfBillingErrors.Rule("signed_in_future", SelfBillingMessages.SignedInFuture);
        }

        var path = command.Document.IsEmpty ? null : await files.SaveAcceptanceAsync(agreement, command.Document, cancellationToken).ConfigureAwait(false);
        agreement.AcceptanceSignedOn = command.SignedOn;
        agreement.AcceptanceReference = command.Reference!.Trim();
        agreement.AcceptanceDocumentPath = path ?? agreement.AcceptanceDocumentPath;
        agreement.AcceptanceSource = "MANUAL";
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["reference"] = agreement.AcceptanceReference, ["has_document"] = path is not null };
        await history.AgreementAsync(agreement, "acceptance_recorded", agreement.Status, payload, SelfBillingVocabulary.UserActor, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return agreement;
    }

    private Task AcceptElectronicallyCoreAsync(SelfBillingAgreement agreement, SupplierPortalIdentity identity, SupplierPortalClient client, CancellationToken cancellationToken)
    {
        RequireStatus(agreement, "agreement_not_acceptable", "The agreement is {status} and cannot be accepted.", SelfBillingVocabulary.PendingApproval, SelfBillingVocabulary.Active, SelfBillingVocabulary.Suspended);
        if (agreement.AcceptedAt is not null)
        {
            throw SelfBillingErrors.Rule("already_accepted", SelfBillingMessages.AlreadyAccepted);
        }

        var now = context.Now;
        agreement.AcceptedAt = now;
        agreement.AcceptedIp = client.IpAddress;
        agreement.AcceptedUserAgent = client.UserAgent is { Length: > 255 } agent ? agent[..255] : client.UserAgent;
        agreement.AcceptedPortalAccessId = identity.User?.Id;
        agreement.AcceptedByLabel = identity.User is { } user ? $"{user.Name} <{user.Email}>" : identity.Supplier.CompanyName;
        agreement.AcceptanceSource = "PORTAL";
        agreement.AcceptanceSignedOn ??= DateOnly.FromDateTime(now);
        agreement.AcceptanceReference ??= "PORTAL-" + now.ToString("yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["portal_access"] = identity.User?.Id };
        return history.AgreementAsync(agreement, "acceptance_electronic", agreement.Status, payload, SelfBillingVocabulary.SupplierActor, cancellationToken);
    }

    private void RequireChecker(SelfBillingAgreement agreement)
    {
        if (context.UserId is { } actor && (agreement.CreatedBy == actor || agreement.SubmittedBy == actor))
        {
            throw SelfBillingErrors.Rule("maker_checker", SelfBillingMessages.MakerChecker);
        }
    }

    private string Submit(SelfBillingAgreement agreement)
    {
        Move(agreement, SelfBillingVocabulary.Draft, SelfBillingVocabulary.PendingApproval);
        agreement.SubmittedBy = context.UserId;
        agreement.SubmittedAt = context.Now;
        agreement.StatusReason = null;
        return "agreement_submitted";
    }

    private async Task<string> ApproveAsync(SelfBillingAgreement agreement, DateOnly today, CancellationToken cancellationToken)
    {
        RequireChecker(agreement);
        if (!SelfBillingMapper.IsAccepted(agreement))
        {
            throw SelfBillingErrors.Rule("acceptance_required", SelfBillingMessages.AcceptanceRequired);
        }

        await RequireNoOverlapAsync(agreement, cancellationToken).ConfigureAwait(false);
        Move(agreement, SelfBillingVocabulary.PendingApproval, SelfBillingVocabulary.Active);
        agreement.DecidedBy = context.UserId;
        agreement.DecidedAt = context.Now;
        agreement.StatusReason = null;
        var first = agreement.EffectiveFrom > today ? agreement.EffectiveFrom : today;
        agreement.NextRunOn = string.Equals(agreement.Frequency, SelfBillingVocabulary.Manual, StringComparison.Ordinal) ? null : first;
        return "agreement_approved";
    }

    private string Reject(SelfBillingAgreement agreement, string? reason)
    {
        RequireChecker(agreement);
        Move(agreement, SelfBillingVocabulary.PendingApproval, SelfBillingVocabulary.Draft);
        agreement.DecidedBy = context.UserId;
        agreement.DecidedAt = context.Now;
        agreement.StatusReason = reason;
        agreement.SubmittedBy = null;
        agreement.SubmittedAt = null;
        return "agreement_rejected";
    }

    private async Task RequireNoOverlapAsync(SelfBillingAgreement agreement, CancellationToken cancellationToken)
    {
        var id = agreement.Id;
        var supplierId = agreement.SupplierId;
        var sourceType = agreement.SourceType;
        var others = await store.Agreements
            .ListAsync(a => a.Id != id && a.SupplierId == supplierId && a.SourceType == sourceType && Overlapping.Contains(a.Status), cancellationToken)
            .ConfigureAwait(false);
        if (others.Any(o => (o.EffectiveTo is null || o.EffectiveTo >= agreement.EffectiveFrom) && (agreement.EffectiveTo is null || o.EffectiveFrom <= agreement.EffectiveTo)))
        {
            throw SelfBillingErrors.Rule("agreement_overlap", SelfBillingMessages.AgreementOverlap);
        }
    }
}
