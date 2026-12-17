// <copyright file="OpenQualityEightDCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="OpenQualityEightDCommand"/> through the opening of quality maintenance.</summary>
/// <param name="book">The 8D book.</param>
/// <param name="mediator">The mediator.</param>
/// <param name="reports">The reports.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OpenQualityEightDCommandHandler(QualityEightDBook book, ISender mediator, IRepository<QmcEightDReport> reports, IUnitOfWork unitOfWork)
    : IRequestHandler<OpenQualityEightDCommand, QualityEightDDto>
{
    /// <inheritdoc />
    public Task<QualityEightDDto> Handle(OpenQualityEightDCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QualityEightDDto> HandleCoreAsync(OpenQualityEightDCommand request, CancellationToken cancellationToken)
    {
        var opening = new OpenEightDReportCommand
        {
            Title = request.Title,
            LeaderId = request.LeadOwnerId,
            Origin = new Optional<string?>("ncr"),
            NcrIds = request.NcrIds,
        };
        var opened = await mediator.Send(opening, cancellationToken).ConfigureAwait(false);
        var report = await book.Reports.RequireAsync(opened.Id, cancellationToken).ConfigureAwait(false);
        QualityEightDBook.Apply(report, request);
        reports.Update(report);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
