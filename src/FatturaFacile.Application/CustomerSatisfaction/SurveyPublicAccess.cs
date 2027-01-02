// <copyright file="SurveyPublicAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The anonymous access of a survey: the token is the only credential. It finds the company of the invitation, makes it the
/// active one and checks that the link still accepts answers.
/// </summary>
/// <param name="everyDispatch">The invitations of every company.</param>
/// <param name="dispatches">The invitations of the active company.</param>
/// <param name="templates">The rules.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="options">The survey settings.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SurveyPublicAccess(
    ICrossTenantReader<SurveyDispatch> everyDispatch,
    IRepository<SurveyDispatch> dispatches,
    IRepository<SurveyTemplate> templates,
    ITenantProvider tenantProvider,
    IOptions<CustomerSatisfactionOptions> options,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Finds the invitation of a token and activates its company.</summary>
    /// <param name="token">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitation.</returns>
    public Task<SurveyDispatch> FindAsync(string token, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(token);
        return FindCoreAsync(token, cancellationToken);
    }

    /// <summary>Opens the link of a token for answering.</summary>
    /// <param name="token">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitation and its rule.</returns>
    public Task<SurveyPublicLink> OpenAsync(string token, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(token);
        return OpenCoreAsync(token, cancellationToken);
    }

    private async Task<SurveyDispatch> FindCoreAsync(string token, CancellationToken cancellationToken)
    {
        var found = (await everyDispatch.ListAsync(d => d.DispatchToken == token, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var tenantId = found?.TenantId ?? throw SurveyErrors.LinkNotFound();
        tenantProvider.SetTenant(tenantId);
        return await dispatches.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.LinkNotFound();
    }

    private async Task<SurveyPublicLink> OpenCoreAsync(string token, CancellationToken cancellationToken)
    {
        var dispatch = await FindCoreAsync(token, cancellationToken).ConfigureAwait(false);
        var template = await templates.GetByIdAsync(dispatch.SurveyTemplateId, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.NotAvailable();
        if (string.Equals(dispatch.Status, SurveyVocabulary.Expired, StringComparison.Ordinal))
        {
            throw SurveyErrors.LinkExpired();
        }

        if (!SurveyVocabulary.CountingStatuses.Contains(dispatch.Status, StringComparer.Ordinal))
        {
            throw SurveyErrors.NotAvailable();
        }

        var answered = string.Equals(dispatch.Status, SurveyVocabulary.Responded, StringComparison.Ordinal);
        var reference = dispatch.SentAt ?? dispatch.ScheduledFor ?? dispatch.CreatedAt;
        if (!answered && reference is { } sent && sent.AddDays(options.Value.LinkExpiryDays) < clock.UtcNow)
        {
            dispatch.Status = SurveyVocabulary.Expired;
            dispatches.Update(dispatch);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw SurveyErrors.LinkExpired();
        }

        return new SurveyPublicLink(dispatch, template);
    }
}
