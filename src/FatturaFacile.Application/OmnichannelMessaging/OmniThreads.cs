// <copyright file="OmniThreads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Finds conversations and completes their views with the names around them.</summary>
/// <param name="threads">The conversations.</param>
/// <param name="messages">The messages.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="members">The member accounts.</param>
/// <param name="labels">The names of the linked records.</param>
/// <param name="mapper">The mapper.</param>
public sealed class OmniThreads(
    IRepository<OmniConversationThread> threads,
    IRepository<OmniMessage> messages,
    IRepository<Contact> contacts,
    IMemberDirectory members,
    OmniEntityLabels labels,
    IMapper mapper)
{
    private const int PreviewLength = 140;

    /// <summary>Gets a tracked conversation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The tenant has no such conversation.</exception>
    public async Task<OmniConversationThread> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await threads.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } ? row : throw OmniErrors.ThreadNotFound();
    }

    /// <summary>Stores a changed conversation and returns its view.</summary>
    /// <param name="thread">The conversation.</param>
    /// <param name="unitOfWork">The unit of work.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<OmniThreadDto> SaveAsync(OmniConversationThread thread, IUnitOfWork unitOfWork, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(thread);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        return SaveCoreAsync(thread, unitOfWork, cancellationToken);
    }

    /// <summary>Maps conversations with contact, operator, linked record and last message.</summary>
    /// <param name="rows">The conversations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the same order.</returns>
    public Task<IReadOnlyList<OmniThreadDto>> PresentAsync(IReadOnlyList<OmniConversationThread> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    private static string? NameOf(Contact contact)
    {
        var name = string.IsNullOrWhiteSpace(contact.CompanyName) ? $"{contact.FirstName} {contact.LastName}".Trim() : contact.CompanyName;
        return name.Length == 0 ? null : name;
    }

    private async Task<OmniThreadDto> SaveCoreAsync(OmniConversationThread thread, IUnitOfWork unitOfWork, CancellationToken cancellationToken)
    {
        threads.Update(thread);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await PresentAsync([thread], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<IReadOnlyList<OmniThreadDto>> PresentCoreAsync(IReadOnlyList<OmniConversationThread> rows, CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var ids = rows.Select(r => r.Id).ToArray();
        var newer = messages.Query();
        var latest = (await messages.ListAsync(m => ids.Contains(m.ThreadId) && !newer.Any(n => n.ThreadId == m.ThreadId && n.CreatedAt > m.CreatedAt), cancellationToken).ConfigureAwait(false))
            .GroupBy(m => m.ThreadId)
            .ToDictionary(g => g.Key, g => g.MaxBy(m => m.Id)!);
        var contactIds = rows.Where(r => r.ContactId is not null).Select(r => r.ContactId!.Value).Distinct().ToArray();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, NameOf);
        var userIds = rows.Where(r => r.AssignedUserId is not null).Select(r => r.AssignedUserId!.Value).Distinct().ToArray();
        var users = (await members.ListAsync(userIds, cancellationToken).ConfigureAwait(false)).ToDictionary(u => u.Id, u => u.Name);
        var linked = await labels.ReadAsync(rows, cancellationToken).ConfigureAwait(false);

        List<OmniThreadDto> views = [];
        foreach (var row in rows)
        {
            var last = latest.GetValueOrDefault(row.Id);
            views.Add(mapper.Map<OmniThreadDto>(row) with
            {
                ContactName = row.ContactId is { } contact ? names.GetValueOrDefault(contact) : null,
                AssignedUserName = row.AssignedUserId is { } user ? users.GetValueOrDefault(user) : null,
                LinkedEntityLabel = row.LinkedEntityId is { } entity ? linked.GetValueOrDefault(entity) : null,
                LastMessagePreview = last?.Body[..Math.Min(last.Body.Length, PreviewLength)],
                LastMessageStatus = last?.DeliveryStatus,
            });
        }

        return views;
    }
}
