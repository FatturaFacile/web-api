// <copyright file="CreateManualRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>
/// Stores the rate. The same value and contract of the day is returned as it is; otherwise a new version supersedes the one in force,
/// which stays as history.
/// </summary>
/// <param name="rates">The rates.</param>
public sealed class CreateManualRateCommandHandler(IRepository<ExchangeRate> rates) : IRequestHandler<CreateManualRateCommand, ExchangeRateDto>
{
    private const string Manual = "manual";

    /// <inheritdoc/>
    public Task<ExchangeRateDto> Handle(CreateManualRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<ExchangeRateDto> HandleCoreAsync(CreateManualRateCommand command, CancellationToken cancellationToken)
    {
        var from = command.Base!.Trim().ToUpperInvariant();
        var to = command.Quote!.Trim().ToUpperInvariant();
        var type = command.RateType ?? ExchangeRateTypes.Mid;
        var day = command.ValidOn!.Value;
        var reference = Clean(command.ContractReference);
        var versions = await rates.ListAsync(
            r => r.Source == from && r.Target == to && r.EffectiveDate == day,
            cancellationToken).ConfigureAwait(false);
        versions = versions
            .Where(r => string.Equals(r.RateType, type, StringComparison.Ordinal) && string.Equals(r.RateSource, Manual, StringComparison.Ordinal))
            .ToList();
        var current = versions.Where(r => r.SupersededBy is null).OrderByDescending(r => r.Version).FirstOrDefault();
        if (current is not null && current.Rate == command.Rate!.Value && string.Equals(current.ContractReference, reference, StringComparison.Ordinal))
        {
            return RateFormat.Present(current);
        }

        var rate = new ExchangeRate(from, to, day, command.Rate!.Value);
        rate.Describe(type, versions.Count == 0 ? 1 : versions.Max(r => r.Version) + 1, Clean(command.Reason), reference);
        rate.EnsureIdentity();
        await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        if (current is not null)
        {
            current.Supersede(rate.Id);
            rates.Update(current);
        }

        return RateFormat.Present(rate);
    }
}
