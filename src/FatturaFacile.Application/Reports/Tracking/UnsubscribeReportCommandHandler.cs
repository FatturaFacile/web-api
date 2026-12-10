// <copyright file="UnsubscribeReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.Tracking;

/// <summary>
/// Handles <see cref="UnsubscribeReportCommand"/>.
/// </summary>
/// <param name="scope">The tracking scope.</param>
/// <param name="directory">The account directory.</param>
/// <param name="blacklist">The suppression list.</param>
/// <param name="audit">The audit trail writer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UnsubscribeReportCommandHandler(
    ReportTrackingScope scope,
    IMfaDirectory directory,
    IRepository<EmailBlacklistEntry> blacklist,
    ReportAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<UnsubscribeReportCommand, UnsubscribedDto>
{
    private const string UnsubscribeNote = "One-click unsubscribe from scheduled ERP daily report";

    /// <inheritdoc/>
    public Task<UnsubscribedDto> Handle(UnsubscribeReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.PreferenceId, cancellationToken);
    }

    private async Task<UnsubscribedDto> HandleCoreAsync(Guid preferenceId, CancellationToken cancellationToken)
    {
        var preference = await scope.OpenPreferenceAsync(preferenceId, cancellationToken).ConfigureAwait(false) ?? throw ReportErrors.PreferenceNotFound();
        preference.Unsubscribe(clock.UtcNow);
        var account = (await directory.ListAsync([preference.UserId], cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var email = account?.Email;
        if (!string.IsNullOrWhiteSpace(email))
        {
            await SuppressAsync(preference.TenantId!.Value, email, cancellationToken).ConfigureAwait(false);
        }

        await audit.RecordAsync(
            new ReportAuditEntry(ReportAuditEvents.Unsubscribed) { UserId = preference.UserId, RecipientEmail = email },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new UnsubscribedDto(Unsubscribed: true, preference.Id);
    }

    private async Task SuppressAsync(Guid tenantId, string email, CancellationToken cancellationToken)
    {
        var normalized = EmailBlacklistEntry.Normalize(email);
        var found = (await blacklist.ListAsync(e => e.TenantId == tenantId && e.Email == normalized, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var entry = found is null ? null : await blacklist.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false);
        if (entry is null)
        {
            entry = new EmailBlacklistEntry(normalized, EmailBlacklistReasons.Unsubscribed);
            await blacklist.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        entry.Revise(EmailBlacklistReasons.Unsubscribed, UnsubscribeNote);
    }
}
