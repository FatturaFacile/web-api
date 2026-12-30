// <copyright file="RegisterOaiCallbacksCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="RegisterOaiCallbacksCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="options">The options.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterOaiCallbacksCommandHandler(
    OaiStore store,
    OaiGatewayClient gateway,
    OaiSettingPresenter presenter,
    ISecretProtector secrets,
    IOptions<OpenApiInvoiceOptions> options,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<RegisterOaiCallbacksCommand, OaiConfigurationDto>
{
    /// <inheritdoc/>
    public Task<OaiConfigurationDto> Handle(RegisterOaiCallbacksCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiConfigurationDto> HandleCoreAsync(RegisterOaiCallbacksCommand request, CancellationToken cancellationToken)
    {
        var row = await store.RequireConfigurationAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var bindings = OaiCallbackBindings.Build(
            row.Country,
            presenter.WebhookAddress(setting, request.RequestBaseUrl),
            secrets.Unprotect(setting.WebhookSecret),
            options.Value.HttpRetries,
            request.Events);
        if (bindings.Count == 0)
        {
            throw OaiErrors.NoCallbackEvents();
        }

        var body = new JsonObject { ["api_configurations"] = bindings.DeepClone() };
        _ = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.UpdateConfiguration(row.Country, row.FiscalId, body), cancellationToken).ConfigureAwait(false);
        row.ApiConfigurationsJson = OaiCallbackBindings.Redact(bindings).ToJsonString();
        row.WebhooksRegisteredAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiConfigurationDto>(row);
    }
}
