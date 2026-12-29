// <copyright file="AssociationMembershipActivator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Admits a member on a pending membership: card number, QR credential, registry type and fee.</summary>
/// <param name="settings">The association settings.</param>
/// <param name="sequence">The document sequence that numbers the cards.</param>
/// <param name="credentials">The credential service.</param>
/// <param name="registryAssignments">The registry assignments.</param>
/// <param name="feePlans">The fee plans.</param>
/// <param name="fees">The fee assigner.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class AssociationMembershipActivator(
    IRepository<AssociationSetting> settings,
    IDocumentSequence sequence,
    AssociationCredentialService credentials,
    IRepository<AssociationRegistryAssignment> registryAssignments,
    IRepository<AssociationFeePlan> feePlans,
    AssociationFeeAssigner fees,
    TimeProvider timeProvider)
{
    private const string CardSequence = "association_card";

    /// <summary>Activates a pending membership. The caller runs it in a transaction and saves the changes.</summary>
    /// <param name="membership">The tracked membership.</param>
    /// <param name="type">The membership type.</param>
    /// <param name="member">The tracked member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ActivateAsync(AssociationMembership membership, AssociationMembershipType type, AssociationMember member, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(membership);
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(member);
        return ActivateCoreAsync(membership, type, member, cancellationToken);
    }

    private async Task ActivateCoreAsync(AssociationMembership membership, AssociationMembershipType type, AssociationMember member, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        if (membership.CardNumber is null)
        {
            var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
            var setting = rows.Count > 0 ? rows[0] : new AssociationSetting();
            var number = await sequence.NextAsync(CardSequence, 0, cancellationToken).ConfigureAwait(false);
            membership.CardSequence = number.SequentialNumber;
            membership.CardNumber = setting.CardPrefix + number.SequentialNumber.ToString(CultureInfo.InvariantCulture).PadLeft(setting.CardPadding, '0');
        }

        // Registry type and fee belong to the admission: reactivating a suspended membership does not repeat them.
        var isAdmission = string.Equals(membership.Status, "pending", StringComparison.Ordinal);
        membership.Status = AssociationMembership.ActiveStatus;
        membership.IssuedOn ??= today;
        membership.StatusReason = null;
        member.Status = "active";

        _ = await credentials.IssueQrAsync(member.Id, membership.ValidTo.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc), cancellationToken).ConfigureAwait(false);
        if (!isAdmission)
        {
            return;
        }

        if (type.RegistryTypeId is { } registryTypeId)
        {
            await registryAssignments.AddAsync(
                new AssociationRegistryAssignment
                {
                    MemberId = member.Id,
                    RegistryTypeId = registryTypeId,
                    YearId = membership.YearId,
                    ValidFrom = membership.ValidFrom,
                    ValidTo = membership.ValidTo,
                },
                cancellationToken).ConfigureAwait(false);
        }

        if (type.FeePlanId is { } planId
            && await feePlans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) is { } plan)
        {
            var startsOn = membership.ValidFrom > today ? membership.ValidFrom : today;
            _ = await fees.AssignAsync(member, plan, membership.Id, startsOn, membership.ValidTo, cancellationToken).ConfigureAwait(false);
        }
    }
}
