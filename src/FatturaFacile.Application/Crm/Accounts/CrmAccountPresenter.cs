// <copyright file="CrmAccountPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Builds account answers with the master data of their contacts.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CrmAccountPresenter(IRepository<Contact> contacts, IMapper mapper)
{
    /// <summary>Presents accounts.</summary>
    /// <param name="accounts">The accounts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers in the same order.</returns>
    public Task<IReadOnlyList<CrmAccountDto>> PresentAsync(IReadOnlyList<CrmAccount> accounts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        return PresentCoreAsync(accounts, cancellationToken);
    }

    private CrmAccountDto Present(CrmAccount account, Contact? contact)
    {
        var dto = mapper.Map<CrmAccountDto>(account);
        dto.Name = string.IsNullOrEmpty(contact?.CompanyName) ? account.Name : contact.CompanyName;
        dto.Contact = contact is null ? null : mapper.Map<CrmAccountContactDto>(contact);
        dto.Tags = CrmText.ReadTags(account.Tags);
        return dto;
    }

    private async Task<IReadOnlyList<CrmAccountDto>> PresentCoreAsync(IReadOnlyList<CrmAccount> accounts, CancellationToken cancellationToken)
    {
        var ids = accounts.Where(a => a.ContactId is not null).Select(a => a.ContactId!.Value).Distinct().ToList();
        var linked = await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var byId = linked.ToDictionary(c => c.Id);
        return [.. accounts.Select(account => Present(account, account.ContactId is { } id ? byId.GetValueOrDefault(id) : null))];
    }
}
