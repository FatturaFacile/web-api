// <copyright file="LinkQualityEightDNcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="LinkQualityEightDNcrCommand"/>.</summary>
/// <param name="book">The 8D book.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LinkQualityEightDNcrCommandHandler(QualityEightDBook book, IUnitOfWork unitOfWork)
    : IRequestHandler<LinkQualityEightDNcrCommand, QualityEightDDto>
{
    /// <inheritdoc />
    public Task<QualityEightDDto> Handle(LinkQualityEightDNcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QualityEightDDto> HandleCoreAsync(LinkQualityEightDNcrCommand request, CancellationToken cancellationToken)
    {
        var report = await book.Reports.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var linked = await book.Reports.LinkedAsync(report.Id, cancellationToken).ConfigureAwait(false);
        var wanted = await book.Reports.ResolveAsync([.. linked.Select(x => x.Id), request.NcrId.Value!.Value], cancellationToken).ConfigureAwait(false);
        await book.Reports.LinkAsync(report.Id, wanted, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
