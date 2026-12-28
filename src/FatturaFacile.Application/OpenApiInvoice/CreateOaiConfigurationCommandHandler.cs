// <copyright file="CreateOaiConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="CreateOaiConfigurationCommand"/>. The password and PIN are forwarded and never stored.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="options">The options.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOaiConfigurationCommandHandler(
    OaiStore store,
    OaiGatewayClient gateway,
    IRepository<OaiCompanyConfiguration> configurations,
    OaiSettingPresenter presenter,
    ISecretProtector secrets,
    IOptions<OpenApiInvoiceOptions> options,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateOaiConfigurationCommand, OaiConfigurationDto>
{
    /// <inheritdoc/>
    public Task<OaiConfigurationDto> Handle(CreateOaiConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiConfigurationDto> HandleCoreAsync(CreateOaiConfigurationCommand request, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var target = gateway.Open(setting);
        var country = OaiText.Read(request.Body, "country")!;
        var payload = OaiPayloadFields.ForCreate(country, request.Body);
        var bind = OaiText.ReadBool(request.Body, "bind_callbacks") ?? true;
        if (bind && payload["api_configurations"] is not JsonArray { Count: > 0 })
        {
            payload["api_configurations"] = OaiCallbackBindings.Build(
                country,
                presenter.WebhookAddress(setting, request.RequestBaseUrl),
                secrets.Unprotect(setting.WebhookSecret),
                options.Value.HttpRetries);
        }

        var reply = await gateway.SendAsync(target, OaiGatewayRequest.CreateConfiguration(country, payload), cancellationToken).ConfigureAwait(false);

        var row = new OaiCompanyConfiguration
        {
            Country = country,
            FiscalId = OaiText.Read(payload, "fiscal_id") ?? string.Empty,
            Name = OaiText.Read(payload, "name") ?? string.Empty,
            Email = OaiText.Read(payload, "email") ?? string.Empty,
        };
        OaiConfigurationMirror.Apply(row, reply.Record, clock.UtcNow);
        if (payload["api_configurations"] is JsonArray { Count: > 0 } bindings)
        {
            row.ApiConfigurationsJson = OaiCallbackBindings.Redact(bindings).ToJsonString();
            row.WebhooksRegisteredAt = clock.UtcNow;
        }

        await configurations.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiConfigurationDto>(row);
    }
}
