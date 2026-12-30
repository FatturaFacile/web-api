// <copyright file="GetContactPreferencesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="GetContactPreferencesQuery"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="preferences">The preference rules.</param>
public sealed class GetContactPreferencesQueryHandler(IRepository<Contact> contacts, ContactPreferences preferences)
    : IRequestHandler<GetContactPreferencesQuery, IReadOnlyList<ContactPreferenceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContactPreferenceDto>> Handle(GetContactPreferencesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.ContactId, cancellationToken);
    }

    private async Task<IReadOnlyList<ContactPreferenceDto>> HandleCoreAsync(Guid contactId, CancellationToken cancellationToken)
    {
        return await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) is { IsDeleted: false }
            ? await preferences.OverviewAsync(contactId, cancellationToken).ConfigureAwait(false)
            : throw CommunicationErrors.ContactNotFound();
    }
}
