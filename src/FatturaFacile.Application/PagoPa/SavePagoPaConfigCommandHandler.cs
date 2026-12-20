// <copyright file="SavePagoPaConfigCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissEbill.Settings;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="SavePagoPaConfigCommand"/>: the secrets are protected before they are stored.</summary>
/// <param name="store">The configurations.</param>
/// <param name="configs">The configurations, to add one.</param>
/// <param name="companies">The companies.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SavePagoPaConfigCommandHandler(
    PagoPaConfigStore store,
    IRepository<PagoPaIntermediaryConfig> configs,
    IRepository<Company> companies,
    ISecretProtector secrets,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SavePagoPaConfigCommand, PagoPaConfigDto>
{
    /// <inheritdoc/>
    public Task<PagoPaConfigDto> Handle(SavePagoPaConfigCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyPlain(PagoPaIntermediaryConfig config, SavePagoPaConfigCommand request)
    {
        config.CreditorFiscalCode = request.CreditorFiscalCode.Or(config.CreditorFiscalCode) ?? config.CreditorFiscalCode;
        config.CreditorName = request.CreditorName.Or(config.CreditorName) ?? config.CreditorName;
        config.StationId = request.StationId.Or(config.StationId) ?? config.StationId;
        config.IntermediaryId = request.IntermediaryId.Or(config.IntermediaryId) ?? config.IntermediaryId;
        config.ApplicationCode = request.ApplicationCode.Or(config.ApplicationCode) ?? config.ApplicationCode;
        config.AuxDigit = request.AuxDigit.Or(config.AuxDigit) ?? config.AuxDigit;
        config.SegregationCode = request.SegregationCode.Or(config.SegregationCode);
        config.CbillCode = request.CbillCode.Or(config.CbillCode);
        config.Transport = request.Transport.Or(config.Transport) ?? config.Transport;
        config.Provider = request.Provider.Or(config.Provider) ?? config.Provider;
        config.GpdBaseUrl = request.GpdBaseUrl.Or(config.GpdBaseUrl);
        config.AcaBaseUrl = request.AcaBaseUrl.Or(config.AcaBaseUrl);
        config.FdrBaseUrl = request.FdrBaseUrl.Or(config.FdrBaseUrl);
        config.AppIoServiceId = request.AppIoServiceId.Or(config.AppIoServiceId);
        config.DefaultIban = request.DefaultIban.Or(config.DefaultIban);
        config.SecondaryIban = request.SecondaryIban.Or(config.SecondaryIban);
        config.IsActive = request.IsActive.Or(config.IsActive) ?? config.IsActive;
        if (request.SplitRules.HasValue)
        {
            config.SplitRules = PagoPaSplitJson.Write([.. (request.SplitRules.Value ?? []).Select(PagoPaSplits.Normalize)]);
        }
    }

    private async Task<PagoPaConfigDto> HandleCoreAsync(SavePagoPaConfigCommand request, CancellationToken cancellationToken)
    {
        await CheckCompanyAsync(request, cancellationToken).ConfigureAwait(false);
        var config = request.Id is { } id
            ? await store.RequireAsync(id, cancellationToken).ConfigureAwait(false)
            : new PagoPaIntermediaryConfig { WebhookSlug = PagoPaConfigStore.NewSlug() };
        config.CompanyId = request.CompanyId.Or(config.CompanyId);
        ApplyPlain(config, request);
        ApplySecrets(config, request);
        if (string.Equals(config.AuxDigit, PagoPaAuxDigits.Aux3, StringComparison.Ordinal) && string.IsNullOrEmpty(config.SegregationCode))
        {
            throw PagoPaErrors.SegregationRequired();
        }

        await CheckStationAsync(config, cancellationToken).ConfigureAwait(false);
        if (request.Id is null)
        {
            config.WebhookSecret ??= secrets.Protect(EbillWebhookSecrets.Generate());
            await configs.AddAsync(config, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PagoPaConfigDto>(config);
    }

    private async Task CheckCompanyAsync(SavePagoPaConfigCommand request, CancellationToken cancellationToken)
    {
        if (request.CompanyId is { HasValue: true, Value: { } companyId })
        {
            var company = await companies.GetByIdAsync(companyId, cancellationToken).ConfigureAwait(false);
            if (company is not { IsDeleted: false })
            {
                throw PagoPaErrors.InvalidCompany();
            }
        }
    }

    private async Task CheckStationAsync(PagoPaIntermediaryConfig config, CancellationToken cancellationToken)
    {
        var id = config.Id;
        var station = config.StationId;
        var creditor = config.CreditorFiscalCode;
        if (await configs.AnyAsync(c => c.Id != id && c.StationId == station && c.CreditorFiscalCode == creditor, cancellationToken).ConfigureAwait(false))
        {
            throw PagoPaErrors.StationTaken();
        }
    }

    private void ApplySecrets(PagoPaIntermediaryConfig config, SavePagoPaConfigCommand request)
    {
        config.ApiKey = Protect(request.ApiKey, config.ApiKey);
        config.MtlsCertificatePem = Protect(request.MtlsCertificatePem, config.MtlsCertificatePem);
        config.MtlsPrivateKeyPem = Protect(request.MtlsPrivateKeyPem, config.MtlsPrivateKeyPem);
        config.AppIoApiKey = Protect(request.AppIoApiKey, config.AppIoApiKey);
        config.WebhookSecret = Protect(request.WebhookSecret, config.WebhookSecret);
    }

    private string? Protect(Optional<string?> value, string? current)
    {
        var protectedValue = value.Value is { Length: > 0 } text ? secrets.Protect(text) : null;
        return value.HasValue ? protectedValue : current;
    }
}
