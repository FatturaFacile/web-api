// <copyright file="UpdateEightDReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="UpdateEightDReportCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="reports">The reports.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateEightDReportCommandHandler(EightDBook book, IRepository<QmcEightDReport> reports, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEightDReportCommand, EightDDto>
{
    /// <inheritdoc/>
    public Task<EightDDto> Handle(UpdateEightDReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDDto> HandleCoreAsync(UpdateEightDReportCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        report.Title = request.Title.Or(report.Title)!;
        report.Kind = request.Kind.Value ?? report.Kind;
        report.TargetDate = request.TargetDate.Or(report.TargetDate);
        if (request.LeaderId.HasValue)
        {
            report.LeaderId = request.LeaderId.Value;
            report.Team = EightDJson.WithLeader(report.Team, request.LeaderId.Value);
        }

        reports.Update(report);
        if (request.NcrIds.HasValue)
        {
            var ncrs = await book.ResolveAsync(request.NcrIds.Value ?? [], cancellationToken).ConfigureAwait(false);
            if (string.Equals(report.Origin, "ncr", StringComparison.Ordinal) && ncrs.Count == 0)
            {
                throw QmcErrors.EightDNcrRequired();
            }

            await book.LinkAsync(report.Id, ncrs, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
