// <copyright file="OpenEightDReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="OpenEightDReportCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OpenEightDReportCommandHandler(EightDBook book, IUnitOfWork unitOfWork) : IRequestHandler<OpenEightDReportCommand, EightDDto>
{
    /// <inheritdoc/>
    public Task<EightDDto> Handle(OpenEightDReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDDto> HandleCoreAsync(OpenEightDReportCommand request, CancellationToken cancellationToken)
    {
        var ids = request.NcrIds.Value ?? [];
        var origin = request.Origin.Value ?? (ids.Count > 0 ? "ncr" : "other");
        if (string.Equals(origin, "ncr", StringComparison.Ordinal) && ids.Count == 0)
        {
            throw QmcErrors.EightDNcrRequired();
        }

        var ncrs = await book.ResolveAsync(ids, cancellationToken).ConfigureAwait(false);
        var report = await book.OpenAsync(request, origin, ncrs, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
