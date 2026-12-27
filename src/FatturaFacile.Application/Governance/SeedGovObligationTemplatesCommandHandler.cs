// <copyright file="SeedGovObligationTemplatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="SeedGovObligationTemplatesCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SeedGovObligationTemplatesCommandHandler(GovernanceAccess access, IRepository<GovObligation> obligations, GovernanceDirectory directory, GovernanceLedger ledger, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<SeedGovObligationTemplatesCommand, GovSeedObligationTemplatesResultDto>
{
    private const int DefaultFirstDueDays = 30;

    /// <inheritdoc/>
    public Task<GovSeedObligationTemplatesResultDto> Handle(SeedGovObligationTemplatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovSeedObligationTemplatesResultDto> HandleCoreAsync(SeedGovObligationTemplatesCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
        var due = input.FirstDueDate ?? clock.Today.AddDays(DefaultFirstDueDays);
        var rows = await obligations.ListAsync(o => o.TemplateKey != null, cancellationToken).ConfigureAwait(false);
        var existing = rows.Select(o => o.TemplateKey).ToHashSet(StringComparer.Ordinal);
        var (created, skipped) = (0, 0);
        foreach (var template in GovObligationTemplates.All.Where(t => input.Frameworks!.Contains(t.Framework, StringComparer.Ordinal)))
        {
            if (existing.Contains(template.Key))
            {
                skipped++;
                continue;
            }

            var obligation = new GovObligation
            {
                TemplateKey = template.Key,
                Framework = template.Framework,
                Jurisdiction = template.Jurisdiction,
                Title = template.Title,
                Description = template.Description,
                LegalReference = template.LegalReference,
                Recurrence = template.Recurrence,
                DueDate = due,
                ReminderDays = template.ReminderDays,
                OwnerId = input.OwnerId,
            };
            await obligations.AddAsync(obligation, cancellationToken).ConfigureAwait(false);
            await ledger.RecordAsync(
                "GOV_OBLIGATION_SEEDED",
                nameof(GovObligation),
                obligation.Id,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["template_key"] = template.Key },
                cancellationToken).ConfigureAwait(false);
            created++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new GovSeedObligationTemplatesResultDto(created, skipped);
    }
}
