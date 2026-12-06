// <copyright file="ReportPrivacyBreachCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Handles <see cref="ReportPrivacyBreachCommand"/> (Laravel "GlobalPrivacyComplianceService::reportDataBreach"): the
/// notification deadline is 72 hours after the discovery, medium, high and critical breaches require the notification of the
/// authority and high and critical ones that of the data subjects.
/// </summary>
/// <param name="breaches">The breach repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ReportPrivacyBreachCommandHandler(
    IRepository<PrivacyDataBreach> breaches,
    IUnitOfWork unitOfWork,
    PrivacyBreachAssembler assembler,
    IDateTimeProvider clock,
    ICurrentUserService currentUser)
    : IRequestHandler<ReportPrivacyBreachCommand, PrivacyDataBreachDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataBreachDto> Handle(ReportPrivacyBreachCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyDataBreachDto> HandleCoreAsync(ReportPrivacyBreachCommand request, CancellationToken cancellationToken)
    {
        var breach = new PrivacyDataBreach(request.Title!, request.Severity!, request.DiscoveredAt ?? clock.UtcNow);
        breach.Report(
            request.Description,
            request.AffectedRecordsCount ?? 0,
            request.AffectedSubjectsCount,
            request.DataCategories ?? [],
            request.LikelyConsequences,
            request.MitigationMeasures,
            currentUser.UserId);
        await breaches.AddAsync(breach, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.ToDto(breach);
    }
}
