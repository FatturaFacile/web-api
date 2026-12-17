// <copyright file="EscalateNcrToEightDCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Handles <see cref="EscalateNcrToEightDCommand"/>.</summary>
/// <param name="book">The non-conformity book.</param>
/// <param name="reports">The 8D book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EscalateNcrToEightDCommandHandler(NcrBook book, EightDBook reports, IUnitOfWork unitOfWork)
    : IRequestHandler<EscalateNcrToEightDCommand, EightDDto>
{
    /// <inheritdoc/>
    public Task<EightDDto> Handle(EscalateNcrToEightDCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDDto> HandleCoreAsync(EscalateNcrToEightDCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (await reports.ActiveForAsync(record.Id, cancellationToken).ConfigureAwait(false) is { } existing)
        {
            return await reports.DescribeAsync(existing, cancellationToken).ConfigureAwait(false);
        }

        var report = await reports.OpenAsync(request, "ncr", [record], cancellationToken).ConfigureAwait(false);
        var (detail, isNew) = await book.DetailOfAsync(record, cancellationToken).ConfigureAwait(false);
        if (!isNew && string.Equals(detail.ExtendedStatus, "draft", StringComparison.Ordinal))
        {
            detail.ExtendedStatus = "open";
            await book.SaveAsync(detail, isNew, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reports.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
