// <copyright file="UpdateQualityEightDCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="UpdateQualityEightDCommand"/>.</summary>
/// <param name="book">The 8D book.</param>
/// <param name="reports">The reports.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateQualityEightDCommandHandler(QualityEightDBook book, IRepository<QmcEightDReport> reports, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateQualityEightDCommand, QualityEightDDto>
{
    /// <inheritdoc />
    public Task<QualityEightDDto> Handle(UpdateQualityEightDCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QualityEightDDto> HandleCoreAsync(UpdateQualityEightDCommand request, CancellationToken cancellationToken)
    {
        var report = await book.Reports.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        QualityEightDBook.Apply(report, request);
        reports.Update(report);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
