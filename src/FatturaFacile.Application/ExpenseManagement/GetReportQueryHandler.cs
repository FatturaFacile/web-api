// <copyright file="GetReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="GetReportQuery"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetReportQueryHandler(ExpenseActors actors, ExpenseReportAccess access, ExpenseReportPresenter presenter)
    : IRequestHandler<GetReportQuery, ExpenseClaimDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimDto> Handle(GetReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimDto> HandleCoreAsync(GetReportQuery request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(report, viewer, cancellationToken).ConfigureAwait(false);
    }
}
