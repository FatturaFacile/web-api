// <copyright file="ReverseRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ReverseRunCommand"/>.</summary>
/// <param name="writer">The run writer.</param>
/// <param name="runs">The runs.</param>
/// <param name="crediting">The credit notes.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReverseRunCommandHandler(RunWriter writer, IRepository<TransferPricingRun> runs, RunCrediting crediting, RunViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<ReverseRunCommand, RunDetailDto>
{
    /// <inheritdoc/>
    public Task<RunDetailDto> Handle(ReverseRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDetailDto> HandleCoreAsync(ReverseRunCommand request, CancellationToken cancellationToken)
    {
        var run = await writer.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(run.Status, TransferPricingRunVocabulary.Reversed, StringComparison.Ordinal))
        {
            throw TransferPricingErrors.RunNotEditable();
        }

        var invoiced = string.Equals(run.Status, TransferPricingRunVocabulary.Invoiced, StringComparison.Ordinal);
        var reason = request.Reason!.Trim();

        // Claimed before any credit note is written: a concurrent reversal fails on the version.
        run.Status = TransferPricingRunVocabulary.Reversed;
        run.ReversalReason = reason;
        run.Version++;
        runs.Update(run);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (invoiced)
        {
            await crediting.CreditAsync(run, reason, cancellationToken).ConfigureAwait(false);
        }

        return await views.DetailAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
