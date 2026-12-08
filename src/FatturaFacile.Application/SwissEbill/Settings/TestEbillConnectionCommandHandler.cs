// <copyright file="TestEbillConnectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Handles <see cref="TestEbillConnectionCommand"/>.
/// </summary>
/// <param name="settings">The issuers.</param>
/// <param name="gateways">The gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TestEbillConnectionCommandHandler(
    EbillSettingStore settings,
    IEbillGatewayResolver gateways,
    ISecretProtector secrets,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<TestEbillConnectionCommand, EbillConnectionTestDto>
{
    private const int MessageMaxLength = 250;

    /// <inheritdoc />
    public Task<EbillConnectionTestDto> Handle(TestEbillConnectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillConnectionTestDto> HandleCoreAsync(TestEbillConnectionCommand request, CancellationToken cancellationToken)
    {
        var setting = request.IssuerId is { } id
            ? await settings.RequireAsync(id, cancellationToken).ConfigureAwait(false)
            : await settings.FindDefaultAsync(cancellationToken).ConfigureAwait(false)
                ?? throw new BusinessRuleViolationException(EbillErrors.NotConfigured, "Swiss eBill is not configured for this company.");
        var result = await gateways.For(setting.Provider)
            .TestConnectionAsync(EbillGatewayTarget.From(setting, secrets), cancellationToken)
            .ConfigureAwait(false);
        var message = result.Message.Length > MessageMaxLength ? result.Message[..MessageMaxLength] : result.Message;
        setting.RecordConnectionTest(clock.UtcNow, result.IsConnected(), result.LatencyMs, message);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new EbillConnectionTestDto(result, EbillSettingPresenter.Present(setting));
    }
}
