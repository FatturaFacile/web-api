// <copyright file="CreateGovControlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CreateGovControlCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The control rules.</param>
/// <param name="controls">The controls.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="sequence">The progressive numbers.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGovControlCommandHandler(GovernanceAccess access, GovernanceControls rules, IRepository<GovControl> controls, GovernanceDirectory directory, GovernanceLedger ledger, IDocumentSequence sequence, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<CreateGovControlCommand, GovControlDto>
{
    /// <inheritdoc/>
    public Task<GovControlDto> Handle(CreateGovControlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovControlDto> HandleCoreAsync(CreateGovControlCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
        var number = await sequence.NextAsync(DocumentTypes.GovernanceControl, clock.Today.Year, cancellationToken).ConfigureAwait(false);
        var control = new GovControl
        {
            Title = input.Title!,
            Description = input.Description,
            ControlType = input.ControlType!,
            Frequency = input.Frequency!,
            FrameworkReference = input.FrameworkReference,
            OwnerId = input.OwnerId,
            Code = number.Number,
        };
        await controls.AddAsync(control, cancellationToken).ConfigureAwait(false);
        if (input.Status is { } status && !string.Equals(status, control.Status, StringComparison.Ordinal))
        {
            await rules.ChangeStatusAsync(control, status, cancellationToken).ConfigureAwait(false);
        }

        await ledger.RecordAsync(
            "GOV_CONTROL_CREATED",
            GovernanceControls.ResourceType,
            control.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["control_type"] = control.ControlType, ["frequency"] = control.Frequency },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(control, withRisks: false, cancellationToken).ConfigureAwait(false);
    }
}
