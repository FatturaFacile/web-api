// <copyright file="SavePreservationConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Saves the digital preservation configuration (owners and administrators); the credentials are protected before they are stored.</summary>
/// <param name="configurations">The configurations.</param>
/// <param name="store">The configuration store.</param>
/// <param name="access">The access rules.</param>
/// <param name="secrets">The protector of secrets.</param>
/// <param name="audit">The audit of the module.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SavePreservationConfigurationCommandHandler(
    IRepository<PreservationConfiguration> configurations,
    PreservationConfigurationStore store,
    TrustAccess access,
    ISecretProtector secrets,
    DigitalPreservationAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SavePreservationConfigurationCommand, PreservationConfigurationDto>
{
    /// <inheritdoc/>
    public Task<PreservationConfigurationDto> Handle(SavePreservationConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Trimmed(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<PreservationConfigurationDto> HandleCoreAsync(SavePreservationConfigurationCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var configuration = await store.FindAsync(cancellationToken).ConfigureAwait(false);
        var before = PreservationConfigurationPresenter.Present(configuration);
        var isNew = configuration is null;
        configuration ??= new PreservationConfiguration();
        configuration.Jurisdiction = request.Jurisdiction!;
        configuration.Provider = request.Provider!;
        configuration.PreservationOfficerName = Trimmed(request.PreservationOfficerName);
        configuration.PreservationOfficerTaxCode = Trimmed(request.PreservationOfficerTaxCode);
        configuration.TsaUrl = Trimmed(request.TsaUrl);
        configuration.AutoSealFrequency = request.AutoSealFrequency!;
        configuration.DefaultRetentionYears = request.DefaultRetentionYears!.Value;
        configuration.IsActive = request.IsActive!.Value;
        if (request.Credentials is { } credentials)
        {
            configuration.Credentials = Protect(credentials);
        }

        if (request.TsaCredentials is { } tsaCredentials)
        {
            configuration.TsaCredentials = Protect(tsaCredentials);
        }

        if (isNew)
        {
            await configurations.AddAsync(configuration, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            configurations.Update(configuration);
        }

        var after = PreservationConfigurationPresenter.Present(configuration);
        await audit.AppendConfigurationAsync(
            configuration,
            isNew ? null : PreservationConfigurationPresenter.Describe(before),
            PreservationConfigurationPresenter.Describe(after),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return after;
    }

    private string? Protect(IReadOnlyDictionary<string, string?> credentials) =>
        credentials.Count == 0 ? null : secrets.Protect(JsonSerializer.Serialize(credentials));
}
