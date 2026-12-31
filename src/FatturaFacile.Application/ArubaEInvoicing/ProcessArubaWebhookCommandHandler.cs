// <copyright file="ProcessArubaWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="ProcessArubaWebhookCommand"/>. The secret of the call finds the company (404 for an unknown endpoint, 401 for a secret that is
/// not known, a connection that is switched off or another Aruba user), the fields are validated (422), a call that repeats one that was processed is
/// acknowledged without being applied again, and every other call is logged and applied inside the company. A call that fails stays logged as failed.
/// </summary>
/// <param name="crossTenant">The configurations of every company.</param>
/// <param name="configurations">The configurations of the active company.</param>
/// <param name="logs">The logs of the calls.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="vault">The vault of the secrets.</param>
/// <param name="validator">Validates the fields of a call.</param>
/// <param name="applier">Applies a call.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the webhook.")]
public sealed class ProcessArubaWebhookCommandHandler(
    ICrossTenantReader<ArubaConfiguration> crossTenant,
    IRepository<ArubaConfiguration> configurations,
    IRepository<ArubaWebhookLog> logs,
    ITenantProvider tenantProvider,
    ArubaCredentialVault vault,
    IValidator<ArubaWebhookPayload> validator,
    ArubaWebhookApplier applier,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ProcessArubaWebhookCommand, ArubaWebhookResultDto>
{
    /// <inheritdoc/>
    public Task<ArubaWebhookResultDto> Handle(ProcessArubaWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string KeyOf(string endpoint, string body) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(endpoint + "\n" + body)));

    private async Task<ArubaConfiguration> AuthenticateAsync(ProcessArubaWebhookCommand request, CancellationToken cancellationToken)
    {
        if (!ArubaWebhookEndpoints.IsKnown(request.Endpoint))
        {
            throw ArubaErrors.WebhookEndpointNotFound();
        }

        var secret = request.Call.Secret;
        var hash = string.IsNullOrEmpty(secret) ? null : ArubaCredentialVault.Hash(secret);
        var candidates = hash is null
            ? []
            : await crossTenant.ListAsync(c => c.WebhookSecretHash == hash, cancellationToken).ConfigureAwait(false);
        return candidates.FirstOrDefault(c => c.Enabled && c.TenantId is not null) ?? throw new UnauthenticatedException("Invalid webhook credentials.");
    }

    private async Task<ArubaWebhookResultDto> HandleCoreAsync(ProcessArubaWebhookCommand request, CancellationToken cancellationToken)
    {
        var found = await AuthenticateAsync(request, cancellationToken).ConfigureAwait(false);
        var call = request.Call;
        tenantProvider.SetTenant(found.TenantId);
        var configuration = await configurations.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false) ?? throw new UnauthenticatedException("Invalid webhook credentials.");
        var username = call.Fields.GetValueOrDefault("username");
        // A call without a user name is refused by the validation below, which names the missing field
        if (!string.IsNullOrWhiteSpace(username) && vault.Reveal(configuration.Username) is { } expected && !string.Equals(expected, username, StringComparison.Ordinal))
        {
            throw new UnauthenticatedException("Invalid webhook credentials.");
        }

        var validation = await validator.ValidateAsync(new ArubaWebhookPayload(request.Endpoint, call.Fields), cancellationToken).ConfigureAwait(false);
        if (!validation.IsValid)
        {
            throw new RequestValidationException(validation.Errors
                .GroupBy(failure => failure.PropertyName, StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => (IReadOnlyList<string>)[.. group.Select(failure => failure.ErrorMessage).Distinct(StringComparer.Ordinal)], StringComparer.Ordinal));
        }

        var key = KeyOf(request.Endpoint, call.Body);
        if (await logs.AnyAsync(l => l.IdempotencyKey == key && l.State == ArubaWebhookStates.Processed, cancellationToken).ConfigureAwait(false))
        {
            return new ArubaWebhookResultDto(ArubaWebhookStates.Duplicate, Duplicate: true);
        }

        var log = new ArubaWebhookLog
        {
            Endpoint = request.Endpoint,
            IdempotencyKey = key,
            ArubaUsername = username,
            Headers = call.Headers,
            Payload = call.Body,
            SourceIp = call.SourceIp,
            SignatureValid = true,
        };
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await ApplyAsync(request, log.Id, configuration, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ArubaWebhookResultDto> ApplyAsync(ProcessArubaWebhookCommand request, Guid logId, ArubaConfiguration configuration, CancellationToken cancellationToken)
    {
        try
        {
            await applier.ApplyAsync(request.Endpoint, request.Call.Fields, configuration, cancellationToken).ConfigureAwait(false);
            await CloseAsync(logId, ArubaWebhookStates.Processed, error: null, cancellationToken).ConfigureAwait(false);
            return new ArubaWebhookResultDto(ArubaWebhookStates.Processed, Duplicate: false);
        }
        catch (DomainException exception)
        {
            unitOfWork.DiscardChanges();
            await CloseAsync(logId, ArubaWebhookStates.Failed, exception.Message, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    private async Task CloseAsync(Guid logId, string state, string? error, CancellationToken cancellationToken)
    {
        var log = await logs.GetByIdAsync(logId, cancellationToken).ConfigureAwait(false);
        if (log is not null)
        {
            log.State = state;
            log.Error = error;
            log.ProcessedAt = clock.UtcNow;
            logs.Update(log);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
