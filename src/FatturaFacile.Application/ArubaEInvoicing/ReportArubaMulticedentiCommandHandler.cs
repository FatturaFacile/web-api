// <copyright file="ReportArubaMulticedentiCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="ReportArubaMulticedentiCommand"/>: owners and administrators only. A report that is not ready is a result; nothing is stored then.</summary>
/// <param name="access">The access rules.</param>
/// <param name="store">The configuration store.</param>
/// <param name="vault">The vault of the secrets.</param>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="multicedenti">The companies of the account.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReportArubaMulticedentiCommandHandler(
    ArubaManagerAccess access,
    ArubaConfigurationStore store,
    ArubaCredentialVault vault,
    IArubaGateway gateway,
    IRepository<ArubaMulticedente> multicedenti,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReportArubaMulticedentiCommand, ArubaMulticedentiReportDto>
{
    /// <inheritdoc/>
    public Task<ArubaMulticedentiReportDto> Handle(ReportArubaMulticedentiCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ArubaMulticedentiReportDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(cancellationToken).ConfigureAwait(false);
        var configuration = await store.RequireAsync(cancellationToken).ConfigureAwait(false);
        var report = await gateway.GetMulticedentiReportAsync(vault.AccountOf(configuration), cancellationToken).ConfigureAwait(false);
        if (!report.Ready)
        {
            return new ArubaMulticedentiReportDto(Ready: false, Reported: 0);
        }

        var rows = (await multicedenti.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(row => row.ArubaId, StringComparer.Ordinal);
        var generatedAt = clock.UtcNow.ToString("O", CultureInfo.InvariantCulture);
        var reported = 0;
        foreach (var usage in report.Usage.Where(u => rows.ContainsKey(u.ArubaId)))
        {
            var row = rows[usage.ArubaId];
            row.UsedSpaceKb = usage.UsedSpaceKb ?? row.UsedSpaceKb;
            row.Report = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["used_space_kb"] = usage.UsedSpaceKb?.ToString(CultureInfo.InvariantCulture),
                ["invoice_count"] = usage.InvoiceCount.ToString(CultureInfo.InvariantCulture),
                ["generated_at"] = generatedAt,
            };
            multicedenti.Update(row);
            reported++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ArubaMulticedentiReportDto(Ready: true, reported);
    }
}
