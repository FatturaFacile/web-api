// <copyright file="ApprovePricingOverrideCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;

/// <summary>
/// Handles <see cref="ApprovePricingOverrideCommand"/> (Laravel "SalesBoundedContextPolicy::approveMarginOverride"): only an owner,
/// admin, sales manager or accountant approves a margin override. The approval is appended to the breach audit log; as in
/// Laravel the approver is recorded as "Sales Director" and nothing checks that the guardrail was breached.
/// </summary>
/// <param name="guard">The manager guard (the owner, admin, accountant and sales manager roles).</param>
/// <param name="guardrails">The guardrail repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ApprovePricingOverrideCommandHandler(
    CommissionAccessGuard guard,
    IRepository<SbcPricingGuardrail> guardrails,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ApprovePricingOverrideCommand, SbcPricingGuardrailDto>
{
    /// <summary>
    /// The name recorded as the approver of an override.
    /// </summary>
    public const string Approver = "Sales Director";

    private const string DefaultReason = "Approved";

    /// <inheritdoc/>
    public Task<SbcPricingGuardrailDto> Handle(ApprovePricingOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SbcPricingGuardrailDto> HandleCoreAsync(ApprovePricingOverrideCommand command, CancellationToken cancellationToken)
    {
        var guardrail = await guardrails.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SbcPricingGuardrail), command.Id);
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var log = JsonNode.Parse(guardrail.BreachAuditLog ?? "[]") as JsonArray ?? [];
        log.Add(new JsonObject
        {
            ["action"] = "manager_override_approved",
            ["approved_by"] = Approver,
            ["reason"] = command.Reason.Value ?? DefaultReason,
            ["at"] = SbcJson.Stamp(clock.UtcNow),
        });
        guardrail.ApproveOverride(Approver, log.ToJsonString());
        guardrails.Update(guardrail);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SbcPricingGuardrailDto>(guardrail);
    }
}
