// <copyright file="GetBillingRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Handles <see cref="GetBillingRunQuery"/>.
/// </summary>
/// <param name="runs">The billing runs.</param>
/// <param name="presenter">The billing run presenter.</param>
public sealed class GetBillingRunQueryHandler(IRepository<BillingRun> runs, BillingRunPresenter presenter) : IRequestHandler<GetBillingRunQuery, BillingRunDto>
{
    /// <inheritdoc/>
    public Task<BillingRunDto> Handle(GetBillingRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<BillingRunDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RecurringContractErrors.Run();
        return await presenter.PresentAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
