// <copyright file="SaveContactPreferenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="SaveContactPreferenceCommand"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="stored">The opt-outs.</param>
/// <param name="preferences">The preference rules.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveContactPreferenceCommandHandler(
    IRepository<Contact> contacts,
    IRepository<ContactChannelPreference> stored,
    ContactPreferences preferences,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveContactPreferenceCommand, IReadOnlyList<ContactPreferenceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContactPreferenceDto>> Handle(SaveContactPreferenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContactPreferenceDto>> HandleCoreAsync(SaveContactPreferenceCommand request, CancellationToken cancellationToken)
    {
        var contactId = request.ContactId;
        if (await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) is not { IsDeleted: false })
        {
            throw CommunicationErrors.ContactNotFound();
        }

        var channel = request.Input.Channel!;
        var found = await stored.ListAsync(p => p.ContactId == contactId && p.Channel == channel && p.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var preference = found.Count > 0 ? found[0] : new ContactChannelPreference { ContactId = contactId, Channel = channel };
        preference.IsOptedOut = request.Input.IsOptedOut!.Value;
        preference.Reason = preference.IsOptedOut ? request.Input.Reason : null;
        preference.ChangedAt = clock.GetUtcNow().UtcDateTime;
        preference.ChangedBy = currentUser.UserId;
        if (found.Count > 0)
        {
            stored.Update(preference);
        }
        else
        {
            await stored.AddAsync(preference, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await preferences.OverviewAsync(contactId, cancellationToken).ConfigureAwait(false);
    }
}
