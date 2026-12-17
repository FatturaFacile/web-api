// <copyright file="GetEightDReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="GetEightDReportQuery"/>.</summary>
/// <param name="book">The book.</param>
public sealed class GetEightDReportQueryHandler(EightDBook book) : IRequestHandler<GetEightDReportQuery, EightDDto>
{
    /// <inheritdoc/>
    public Task<EightDDto> Handle(GetEightDReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDDto> HandleCoreAsync(GetEightDReportQuery request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
