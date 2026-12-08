// <copyright file="CancelEbillTransmissionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Handles <see cref="CancelEbillTransmissionCommand"/>: a transmission the gateway holds is recalled there first, one
/// that never left is simply cancelled.
/// </summary>
/// <param name="store">The transmissions.</param>
/// <param name="settings">The issuers.</param>
/// <param name="gateways">The gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelEbillTransmissionCommandHandler(
    EbillTransmissionStore store,
    EbillSettingStore settings,
    IEbillGatewayResolver gateways,
    ISecretProtector secrets,
    EbillTransmissionLifecycle lifecycle,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelEbillTransmissionCommand, EbillTransmissionDto>
{
    private const int GatewayConflict = 409;

    /// <inheritdoc />
    public Task<EbillTransmissionDto> Handle(CancelEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillTransmissionDto> HandleCoreAsync(CancelEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        var transmission = await store.RequireAsync(request.TransmissionId, cancellationToken).ConfigureAwait(false);
        if (!EbillTransmissionStatuses.CanTransition(transmission.Status, EbillTransmissionStatuses.Cancelled))
        {
            throw new ConflictException(EbillErrors.CannotCancel, "This eBill can no longer be recalled.");
        }

        var transaction = transmission.SixTransactionId;
        if (transaction is not null)
        {
            await RecallAsync(transmission, transaction, cancellationToken).ConfigureAwait(false);
        }

        // Once the gateway accepted the recall the outcome is recorded even if the client went away.
        await lifecycle.TransitionAsync(
            transmission,
            EbillTransmissionStatuses.Cancelled,
            EbillEventSources.User,
            new EbillTransitionNote { Details = EbillDetails.Of(("recalled", transaction is not null)) },
            CancellationToken.None).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
        return EbillTransmissionPresenter.Present(transmission);
    }

    private async Task RecallAsync(EbillTransmission transmission, string transaction, CancellationToken cancellationToken)
    {
        var setting = await settings.FindForTransmissionAsync(transmission.IssuerSettingId, cancellationToken).ConfigureAwait(false)
            ?? throw new BusinessRuleViolationException(EbillErrors.NotConfigured, "Swiss eBill is not configured for this company.");
        try
        {
            await gateways.For(setting.Provider)
                .RecallAsync(EbillGatewayTarget.From(setting, secrets), transaction, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (EbillGatewayException exception) when (exception.GatewayStatus == GatewayConflict)
        {
            throw new ConflictException(EbillErrors.CannotCancel, exception.Message);
        }
        catch (EbillGatewayException exception)
        {
            throw new UpstreamFailureException(EbillErrors.GatewayError, exception.Message);
        }
    }
}
