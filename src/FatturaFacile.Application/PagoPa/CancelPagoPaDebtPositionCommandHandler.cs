// <copyright file="CancelPagoPaDebtPositionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Handles <see cref="CancelPagoPaDebtPositionCommand"/>. A position that GPD may hold is withdrawn there first: when GPD does not
/// answer, nothing is changed here, so the debtor is never left with a notice that can still be paid and a position that says it cannot.
/// </summary>
/// <param name="positions">The debt positions.</param>
/// <param name="installments">The installments.</param>
/// <param name="configs">The configurations.</param>
/// <param name="gateways">The PagoPA gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed partial class CancelPagoPaDebtPositionCommandHandler(
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaInstallment> installments,
    PagoPaConfigStore configs,
    IPagoPaGatewayResolver gateways,
    ISecretProtector secrets,
    PagoPaDebtPositionReader reader,
    IUnitOfWork unitOfWork,
    ILogger<CancelPagoPaDebtPositionCommandHandler> logger)
    : IRequestHandler<CancelPagoPaDebtPositionCommand, PagoPaDebtPositionDto>
{
    /// <inheritdoc/>
    public Task<PagoPaDebtPositionDto> Handle(CancelPagoPaDebtPositionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [LoggerMessage(EventId = 11260, Level = LogLevel.Warning, Message = "The debt position {DebtPositionId} was not withdrawn from GPD")]
    private static partial void LogFailure(ILogger logger, Exception exception, Guid debtPositionId);

    private static bool WasPaid(PagoPaDebtPosition position) =>
        position.PaidAmountCents > 0 || !string.Equals(position.PaymentStatus, PagoPaPaymentStatuses.Unpaid, StringComparison.Ordinal);

    private async Task<PagoPaDebtPositionDto> HandleCoreAsync(CancelPagoPaDebtPositionCommand request, CancellationToken cancellationToken)
    {
        var position = await positions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (position is not { IsDeleted: false })
        {
            throw PagoPaErrors.DebtPositionNotFound();
        }

        if (string.Equals(position.GpdSyncStatus, GpdSyncStatuses.Cancelled, StringComparison.Ordinal))
        {
            return await reader.PresentAsync(position, withDetails: true, cancellationToken).ConfigureAwait(false);
        }

        if (WasPaid(position))
        {
            throw PagoPaErrors.CancelNotAllowed();
        }

        if (!string.Equals(position.GpdSyncStatus, GpdSyncStatuses.Draft, StringComparison.Ordinal))
        {
            await WithdrawAsync(position, cancellationToken).ConfigureAwait(false);
        }

        position.GpdSyncStatus = GpdSyncStatuses.Cancelled;
        await CancelInstallmentsAsync(position.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(position, withDetails: true, cancellationToken).ConfigureAwait(false);
    }

    private async Task WithdrawAsync(PagoPaDebtPosition position, CancellationToken cancellationToken)
    {
        var config = await configs.RequireAsync(position.ConfigId, cancellationToken).ConfigureAwait(false);
        try
        {
            await gateways.For(config.Provider)
                .CancelAsync(PagoPaConfigConnection.Target(config, secrets), config.CreditorFiscalCode, position.Id.ToString("N"), cancellationToken)
                .ConfigureAwait(false);
        }
        catch (PagoPaGatewayException exception)
        {
            LogFailure(logger, exception, position.Id);
            throw PagoPaErrors.CancelFailed();
        }
    }

    private async Task CancelInstallmentsAsync(Guid positionId, CancellationToken cancellationToken)
    {
        var plan = await installments.ListAsync(i => i.DebtPositionId == positionId && !i.IsDeleted, cancellationToken).ConfigureAwait(false);
        foreach (var listed in plan.Where(i => string.Equals(i.Status, PagoPaInstallmentStatuses.Unpaid, StringComparison.Ordinal)))
        {
            var installment = await installments.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false);
            installment!.Status = PagoPaInstallmentStatuses.Cancelled;
        }
    }
}
