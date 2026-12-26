// <copyright file="SyncOaiConfigurationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="SyncOaiConfigurationsCommand"/>. Every country is read before any row changes per country.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncOaiConfigurationsCommandHandler(
    OaiStore store,
    OaiGatewayClient gateway,
    IRepository<OaiCompanyConfiguration> configurations,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SyncOaiConfigurationsCommand, OaiSyncResultDto>
{
    /// <inheritdoc/>
    public Task<OaiSyncResultDto> Handle(SyncOaiConfigurationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiSyncResultDto> HandleCoreAsync(SyncOaiConfigurationsCommand request, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var target = gateway.Open(setting);
        var countries = request.Country is { } only ? [only] : setting.EnabledCountries.Split(',', StringSplitOptions.RemoveEmptyEntries);
        var synced = 0;
        var removed = 0;

        foreach (var country in countries)
        {
            var reply = await gateway.SendAsync(target, OaiGatewayRequest.ListConfigurations(country), cancellationToken).ConfigureAwait(false);
            var known = (await store.ConfigurationsAsync(country, cancellationToken).ConfigureAwait(false)).ToList();
#pragma warning disable IDE0028 // The set needs its comparer.
            HashSet<string> seen = new(StringComparer.Ordinal);
#pragma warning restore IDE0028
            foreach (var record in reply.Records())
            {
                var fiscalId = OaiText.Cut(OaiText.Read(record, "fiscal_id"), 40);
                if (string.IsNullOrEmpty(fiscalId))
                {
                    continue;
                }

                var row = known.Find(c => string.Equals(c.FiscalId, fiscalId, StringComparison.Ordinal));
                if (row is null)
                {
                    row = new OaiCompanyConfiguration { Country = country, FiscalId = fiscalId };
                    await configurations.AddAsync(row, cancellationToken).ConfigureAwait(false);
                    known.Add(row);
                }

                OaiConfigurationMirror.Apply(row, record, clock.UtcNow);
                _ = seen.Add(fiscalId);
                synced++;
            }

            foreach (var gone in known.Where(c => !seen.Contains(c.FiscalId)))
            {
                configurations.Remove(gone);
                removed++;
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new OaiSyncResultDto(synced, removed);
    }
}
