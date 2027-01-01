// <copyright file="RouteCrmLeadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="RouteCrmLeadCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="router">The router.</param>
/// <param name="audit">The audit.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RouteCrmLeadCommandHandler(
    IRepository<CrmLead> leads,
    CrmLeadRouter router,
    CrmLeadAudit audit,
    CrmLeadNotifier notifier,
    CrmLeadPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RouteCrmLeadCommand, CrmLeadRoutedDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadRoutedDto> Handle(RouteCrmLeadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadRoutedDto> HandleCoreAsync(RouteCrmLeadCommand request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        var outcome = await router.RouteAsync(lead, cancellationToken).ConfigureAwait(false);
        leads.Update(lead);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["assigned_user_id"] = outcome.AssignedUserId?.ToString(),
            ["routing_rule_id"] = outcome.RuleId?.ToString(),
            ["default_rule"] = outcome.DefaultRule,
        };
        await audit.RecordAsync("LEAD_ASSIGNED", nameof(CrmLead), lead.Id, details, cancellationToken).ConfigureAwait(false);
        if (outcome.AssignedUserId is { } user)
        {
            await notifier.AssignedAsync(user, lead, cancellationToken).ConfigureAwait(false);
        }

        return new CrmLeadRoutedDto((await presenter.PresentAsync([lead], cancellationToken).ConfigureAwait(false))[0], outcome);
    }
}
