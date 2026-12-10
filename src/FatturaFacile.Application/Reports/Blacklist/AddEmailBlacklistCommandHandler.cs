// <copyright file="AddEmailBlacklistCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// Handles <see cref="AddEmailBlacklistCommand"/>: the entry of the company for the address is updated, or created when there
/// is none (Laravel "updateOrCreate"); a global entry for the same address is left alone.
/// </summary>
/// <param name="entries">The suppression list.</param>
/// <param name="access">The report access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddEmailBlacklistCommandHandler(
    IRepository<EmailBlacklistEntry> entries,
    ReportAccess access,
    IUnitOfWork unitOfWork) : IRequestHandler<AddEmailBlacklistCommand, EmailBlacklistEntryDto>
{
    /// <inheritdoc/>
    public Task<EmailBlacklistEntryDto> Handle(AddEmailBlacklistCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmailBlacklistEntryDto> HandleCoreAsync(AddEmailBlacklistCommand command, CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var email = EmailBlacklistEntry.Normalize(command.Email);
        var found = (await entries.ListAsync(e => e.TenantId == tenantId && e.Email == email, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var entry = found is null ? null : await entries.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false);
        if (entry is null)
        {
            entry = new EmailBlacklistEntry(email, command.Reason!);
            await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        entry.Revise(command.Reason!, command.Notes);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return EmailBlacklistPresenter.Present(entry);
    }
}
