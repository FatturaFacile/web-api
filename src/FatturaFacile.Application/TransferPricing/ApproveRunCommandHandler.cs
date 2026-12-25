// <copyright file="ApproveRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ApproveRunCommand"/>.</summary>
/// <param name="writer">The run writer.</param>
/// <param name="approval">The approval rules.</param>
/// <param name="invoicing">The invoicing.</param>
/// <param name="views">The views.</param>
public sealed class ApproveRunCommandHandler(RunWriter writer, RunApproval approval, RunInvoicing invoicing, RunViews views)
    : IRequestHandler<ApproveRunCommand, RunDetailDto>
{
    /// <inheritdoc/>
    public Task<RunDetailDto> Handle(ApproveRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDetailDto> HandleCoreAsync(ApproveRunCommand request, CancellationToken cancellationToken)
    {
        var run = await writer.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);

        // The run is claimed before any document is written.
        await approval.ClaimAsync(run, cancellationToken).ConfigureAwait(false);
        await invoicing.IssueAsync(run, cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
