// <copyright file="MemberPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Shapes the people of the registry for the staff, hiding what the role may not see.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class MemberPresenter(AssociationCapabilityGate gate, IRepository<Contact> contacts, TimeProvider timeProvider)
{
    /// <summary>Presents some people.</summary>
    /// <param name="people">The people.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records, in the same order.</returns>
    public Task<IReadOnlyList<MemberDto>> PresentAsync(IReadOnlyList<AssociationMember> people, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(people);
        return PresentCoreAsync(people, cancellationToken);
    }

    private static IReadOnlyDictionary<string, JsonElement> Custom(string? json) =>
        (string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json))
        ?? (IReadOnlyDictionary<string, JsonElement>)ReadOnlyDictionary<string, JsonElement>.Empty;

    private async Task<IReadOnlyList<MemberDto>> PresentCoreAsync(IReadOnlyList<AssociationMember> people, CancellationToken cancellationToken)
    {
        if (people.Count == 0)
        {
            return [];
        }

        var manage = await gate.CanManageAsync(cancellationToken).ConfigureAwait(false);
        var health = await gate.CanSeeHealthAsync(cancellationToken).ConfigureAwait(false);
        var ids = people.Select(m => m.ContactId).Distinct().ToList();
        var cards = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        return
        [
            .. people.Select(m =>
            {
                var card = cards.GetValueOrDefault(m.ContactId);
                return new MemberDto(
                    m.Id,
                    m.ContactId,
                    m.FamilyId,
                    m.Status,
                    card?.FirstName,
                    card?.LastName,
                    card?.CompanyName,
                    card?.Email,
                    card?.Phone,
                    m.JoinedOn,
                    m.LeftOn,
                    m.IsMinor(today),
                    m.BirthDate,
                    m.BirthPlace,
                    m.Gender,
                    m.TaxCode,
                    Custom(m.CustomFieldsJson))
                {
                    IdentityDocument = manage ? m.IdentityDocument : null,
                    InternalNotes = manage ? m.InternalNotes : null,
                    EmergencyContact = manage ? m.EmergencyContact : null,
                    HealthNotes = health ? m.HealthNotes : null,
                    Allergies = health ? m.Allergies : null,
                };
            }),
        ];
    }
}
