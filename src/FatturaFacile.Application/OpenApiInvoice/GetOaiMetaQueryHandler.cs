// <copyright file="GetOaiMetaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiMetaQuery"/>.</summary>
/// <param name="clock">The clock.</param>
public sealed class GetOaiMetaQueryHandler(IDateTimeProvider clock) : IRequestHandler<GetOaiMetaQuery, OaiMetaDto>
{
    private static readonly IReadOnlyList<string> StoreActions = ["close", "emergency-report", "offline-communication", "inactivity-communication"];

    /// <inheritdoc/>
    public Task<OaiMetaDto> Handle(GetOaiMetaQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new OaiMetaDto(
            OaiCountries.All,
            OaiCountries.Configurable,
            OaiEnvironments.All,
            OaiCountries.Configurable.ToDictionary(c => c, OaiCountries.CallbackEvents, StringComparer.Ordinal),
            StoreActions,
            OaiReceiptQueueWindow.Describe(clock.UtcNow)));
}
