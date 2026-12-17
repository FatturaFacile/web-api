// <copyright file="ComplaintRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>The input rules of complaints.</summary>
/// <param name="references">The member and contact checks.</param>
/// <param name="nonconformities">The non-conformities.</param>
/// <param name="actions">The actions.</param>
public sealed class ComplaintRules(
    NonconformityReferences references,
    IRepository<QualityNonconformity> nonconformities,
    IRepository<QualityCapaAction> actions)
{
    /// <summary>Checks the fields of a complaint.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the complaint is being registered.</param>
    public static void Check(ICollection<ValidationFailure> failures, ComplaintFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        var defaulted = creating ? Presence.Optional : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "customer_name", body.CustomerName, required, 190);
        ContractRules.Text(failures, "description", body.Description, required, 4000);
        ContractRules.Text(failures, "reference", body.Reference, Presence.Optional, 120);
        ContractRules.Text(failures, "product_description", body.ProductDescription, Presence.Optional, 190);
        ContractRules.OneOf(failures, "channel", body.Channel, defaulted, QualityVocabulary.ComplaintChannels);
        ContractRules.OneOf(failures, "severity", body.Severity, defaulted, QualityVocabulary.Severities);
        if (!creating)
        {
            _ = ContractRules.Filled(failures, "received_at", body.ReceivedAt, Presence.RequiredWhenSent);
        }
    }

    /// <summary>Checks that the owner is a member and the contact exists.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, ComplaintFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CheckReferencesCoreAsync(failures, body, cancellationToken);
    }

    /// <summary>Checks that the owner is a member.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="ownerId">The owner.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckOwnerAsync(ICollection<ValidationFailure> failures, Guid? ownerId, CancellationToken cancellationToken) =>
        references.CheckOwnerAsync(failures, ownerId, cancellationToken);

    /// <summary>Checks that at least one record is given and that each one exists.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="nonconformityId">The non-conformity.</param>
    /// <param name="capaActionId">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckLinkAsync(ICollection<ValidationFailure> failures, Guid? nonconformityId, Guid? capaActionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckLinkCoreAsync(failures, nonconformityId, capaActionId, cancellationToken);
    }

    private async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, ComplaintFields body, CancellationToken cancellationToken)
    {
        await references.CheckOwnerAsync(failures, body.OwnerId.Value, cancellationToken).ConfigureAwait(false);
        await references.CheckContactAsync(failures, body.ContactId.Value, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckLinkCoreAsync(ICollection<ValidationFailure> failures, Guid? nonconformityId, Guid? capaActionId, CancellationToken cancellationToken)
    {
        if (nonconformityId is null && capaActionId is null)
        {
            ContractRules.Add(failures, "nonconformity_id", "The nonconformity id field is required when capa action id is not present.");
            ContractRules.Add(failures, "capa_action_id", "The capa action id field is required when nonconformity id is not present.");
            return;
        }

        if (nonconformityId is { } record && !await nonconformities.AnyAsync(x => x.Id == record, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "nonconformity_id", "The selected nonconformity id is invalid.");
        }

        if (capaActionId is { } action && !await actions.AnyAsync(x => x.Id == action, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "capa_action_id", "The selected capa action id is invalid.");
        }
    }
}
