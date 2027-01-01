// <copyright file="AssignCrmTerritoriesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Territories;

/// <summary>Handles <see cref="AssignCrmTerritoriesCommand"/>.</summary>
/// <param name="territories">The territories.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignCrmTerritoriesCommandHandler(
    IRepository<CrmSalesTerritory> territories,
    IRepository<CrmAccount> accounts,
    IRepository<Contact> contacts,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignCrmTerritoriesCommand, CrmTerritoryAssignmentDto>
{
    /// <inheritdoc/>
    public Task<CrmTerritoryAssignmentDto> Handle(AssignCrmTerritoriesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<CrmTerritoryAssignmentDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var active = (await territories.ListAsync(t => t.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(t => t.Priority).ThenBy(t => t.Code, StringComparer.Ordinal)
            .Select(t => (Territory: t, Criteria: CrmTerritoryRules.Read(t.Criteria)))
            .ToList();
        var all = await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var contactIds = all.Where(a => a.ContactId is not null).Select(a => a.ContactId!.Value).Distinct().ToList();
        var countries = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.Country);
        var (assigned, unmatched, manual) = (0, 0, 0);
        foreach (var account in all)
        {
            if (string.Equals(account.TerritorySource, "manual", StringComparison.Ordinal))
            {
                manual++;
                continue;
            }

            var country = account.ContactId is { } contactId ? countries.GetValueOrDefault(contactId) : null;
            var match = active.Find(t => CrmTerritoryRules.Matches(account, country, t.Criteria)).Territory;
            if (match is null)
            {
                unmatched++;
            }
            else
            {
                assigned++;
                account.OwnerUserId ??= match.OwnerUserId;
            }

            if (account.TerritoryId != match?.Id)
            {
                account.TerritoryId = match?.Id;
                account.TerritorySource = match is null ? null : "rule";
                account.TerritoryAssignedAt = match is null ? null : clock.UtcNow;
            }

            accounts.Update(account);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CrmTerritoryAssignmentDto(assigned, unmatched, manual);
    }
}
