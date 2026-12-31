// <copyright file="SubmitCustomsDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Gateways;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="SubmitCustomsDeclarationCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="composer">The messages.</param>
/// <param name="log">The exchanged messages.</param>
/// <param name="clock">The clock.</param>
/// <param name="publisher">Announces accepted import declarations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitCustomsDeclarationCommandHandler(
    CustomsDeclarationStore store,
    CustomsMessageComposer composer,
    IRepository<CustomsGatewayMessage> log,
    IDateTimeProvider clock,
    IPublisher publisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitCustomsDeclarationCommand, CustomsDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(SubmitCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDeclarationDto> HandleCoreAsync(SubmitCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(declaration.Status, CustomsDeclarationStatuses.Validated, StringComparison.Ordinal))
        {
            throw CustomsErrors.DeclarationNotValidated();
        }

        var lines = await store.ItemsAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        var setup = await composer.SettingsAsync(cancellationToken).ConfigureAwait(false);
        var gateway = CustomsGateways.For(setup.Channel, clock.UtcNow.Year);
        var transitStub = string.Equals(declaration.DeclarationType, CustomsDeclarationTypes.Transit, StringComparison.Ordinal)
            && string.Equals(gateway.Name, CustomsChannels.Local, StringComparison.Ordinal);
        var message = transitStub
            ? JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal) { ["trader_declaration_number"] = declaration.TraderDeclarationNumber, ["type"] = declaration.DeclarationType })
            : (await composer.ComposeAsync(declaration, lines, cancellationToken).ConfigureAwait(false)).Content;

        await RecordAsync(declaration.Id, gateway.Name, CustomsGatewayMessage.Outbound, message, outcome: null, cancellationToken).ConfigureAwait(false);
        var result = await gateway.SubmitAsync(message, cancellationToken).ConfigureAwait(false);

        var now = clock.UtcNow;
        declaration.Status = result.IsAccepted ? CustomsDeclarationStatuses.Accepted : CustomsDeclarationStatuses.Rejected;
        declaration.Gateway = gateway.Name;
        declaration.CustomsRegime = string.Equals(gateway.Name, CustomsChannels.Local, StringComparison.Ordinal) ? declaration.CustomsRegime : gateway.Name;
        declaration.SubmittedAt = now;
        declaration.AcceptedAt = result.IsAccepted ? now : null;
        declaration.Mrn = result.Mrn;
        declaration.MrnVersion = result.Version;
        declaration.RejectionReason = result.RejectionReason;
        await RecordAsync(declaration.Id, gateway.Name, CustomsGatewayMessage.Inbound, result.Response, result.IsAccepted ? "accepted" : "rejected", cancellationToken).ConfigureAwait(false);
        if (result.IsAccepted)
        {
            await publisher.Publish(new CustomsImportDeclarationAcceptedNotification(declaration.Id, "declaration_accepted"), cancellationToken).ConfigureAwait(false);
        }

        return store.Present(declaration, lines);
    }

    private async Task RecordAsync(Guid declarationId, string gateway, string direction, string content, string? outcome, CancellationToken cancellationToken)
    {
        await log.AddAsync(
            new CustomsGatewayMessage
            {
                DeclarationId = declarationId,
                Gateway = gateway,
                Direction = direction,
                MessageType = string.Equals(direction, CustomsGatewayMessage.Outbound, StringComparison.Ordinal)
                    ? CustomsGatewayMessage.DeclarationMessage
                    : CustomsGatewayMessage.DeclarationResponse,
                Content = content,
                Sha256 = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(content))),
                Outcome = outcome,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
