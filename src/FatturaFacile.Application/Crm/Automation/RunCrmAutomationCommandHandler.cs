// <copyright file="RunCrmAutomationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Handles <see cref="RunCrmAutomationCommand"/>.</summary>
/// <param name="runner">The runner.</param>
public sealed class RunCrmAutomationCommandHandler(
    CrmAutomationRunner runner)
    : IRequestHandler<RunCrmAutomationCommand, CrmAutomationRunDto>
{
    /// <inheritdoc/>
    public Task<CrmAutomationRunDto> Handle(RunCrmAutomationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<CrmAutomationRunDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        new(await runner.ProcessDueAsync(cancellationToken).ConfigureAwait(false));
}
