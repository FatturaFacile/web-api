// <copyright file="PagoPaPublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Publishes debt positions to GPD within the request. There is no job queue, so one attempt is made: a position that GPD does not
/// accept stays "pending_publish" and the next publication tries it again.
/// </summary>
/// <param name="gateways">The PagoPA gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="installments">The installments.</param>
/// <param name="notifier">The App IO notifier.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed partial class PagoPaPublisher(
    IPagoPaGatewayResolver gateways,
    ISecretProtector secrets,
    IRepository<PagoPaInstallment> installments,
    PagoPaAppIoNotifier notifier,
    IUnitOfWork unitOfWork,
    ILogger<PagoPaPublisher> logger)
{
    /// <summary>Builds what GPD is sent for a position, and refuses a position that cannot be paid anywhere; nothing is changed.</summary>
    /// <param name="config">The configuration of the creditor.</param>
    /// <param name="position">The debt position.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    public Task<PagoPaPublishRequest> PrepareAsync(PagoPaIntermediaryConfig config, PagoPaDebtPosition position, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(position);
        return PrepareCoreAsync(config, position, cancellationToken);
    }

    /// <summary>
    /// Sends a prepared position to GPD and saves the outcome. The cancellation of the request is not observed: once GPD may hold the
    /// position, the outcome has to be recorded.
    /// </summary>
    /// <param name="config">The configuration of the creditor.</param>
    /// <param name="position">The tracked debt position.</param>
    /// <param name="request">What <see cref="PrepareAsync"/> built.</param>
    /// <param name="notifyAppIo">Whether the debtor is told on the App IO once the position is published.</param>
    /// <returns>A task that completes when the outcome is saved.</returns>
    public Task PublishAsync(PagoPaIntermediaryConfig config, PagoPaDebtPosition position, PagoPaPublishRequest request, bool notifyAppIo)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(request);
        return PublishCoreAsync(config, position, request, notifyAppIo);
    }

    /// <summary>Tells the debtor of a published position on the App IO, once, and saves.</summary>
    /// <param name="config">The configuration of the creditor.</param>
    /// <param name="position">The tracked debt position.</param>
    /// <returns>A task that completes when the outcome is saved.</returns>
    public Task NotifyAsync(PagoPaIntermediaryConfig config, PagoPaDebtPosition position)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(position);
        return NotifyCoreAsync(config, position);
    }

    [LoggerMessage(EventId = 11204, Level = LogLevel.Warning, Message = "The debt position {DebtPositionId} was not published")]
    private static partial void LogFailure(ILogger logger, Exception exception, Guid debtPositionId);

    private static PagoPaPublishPayment Single(PagoPaIntermediaryConfig config, PagoPaDebtPosition position)
    {
        var rules = PagoPaSplitJson.Rules(position.MultiBeneficiarySplits);
        var shares = PagoPaSplits.Shares(rules, position.AmountCents);
        var lines = PagoPaSplits.Lines(rules, shares, config.DefaultIban, position.AmountCents, position.AmountCents);
        return new PagoPaPublishPayment(position.Iuv, position.NoticeNumber, position.AmountCents, position.DueDate, lines);
    }

    private async Task<PagoPaPublishRequest> PrepareCoreAsync(PagoPaIntermediaryConfig config, PagoPaDebtPosition position, CancellationToken cancellationToken)
    {
        IReadOnlyList<PagoPaPublishPayment> payments = position.IsInstallmentPlan
            ? await PlanAsync(position, cancellationToken).ConfigureAwait(false)
            : [Single(config, position)];
        return payments.Any(p => p.Transfers.Count == 0)
            ? throw PagoPaErrors.NoIban()
            : new PagoPaPublishRequest(
                position.Id.ToString("N"),
                config.CreditorFiscalCode,
                config.CreditorName,
                config.StationId,
                position.DebtorFullName,
                position.DebtorFiscalCode,
                position.Causale,
                position.DueDate,
                position.ValidityDate,
                payments);
    }

    private async Task<List<PagoPaPublishPayment>> PlanAsync(PagoPaDebtPosition position, CancellationToken cancellationToken)
    {
        var positionId = position.Id;
        var plan = await installments.ListAsync(i => i.DebtPositionId == positionId, cancellationToken).ConfigureAwait(false);
        return [.. plan.OrderBy(i => i.InstallmentNumber).Select(i => new PagoPaPublishPayment(i.Iuv, i.NoticeNumber, i.AmountCents, i.DueDate, PagoPaSplitJson.Transfers(i.TransferBreakdown)))];
    }

    private async Task PublishCoreAsync(PagoPaIntermediaryConfig config, PagoPaDebtPosition position, PagoPaPublishRequest request, bool notifyAppIo)
    {
        var none = CancellationToken.None;
        position.GpdSyncStatus = GpdSyncStatuses.PendingPublish;
        try
        {
            var receipt = await gateways.For(config.Provider)
                .PublishAsync(PagoPaConfigConnection.Target(config, secrets), request, none)
                .ConfigureAwait(false);
            position.GpdSyncStatus = GpdSyncStatuses.Published;
            position.GpdPublishedAt = receipt.PublishedAt;
            position.AcaExternalId = receipt.ExternalId;
        }
        catch (PagoPaGatewayException exception)
        {
            LogFailure(logger, exception, position.Id);
        }

        _ = await unitOfWork.SaveChangesAsync(none).ConfigureAwait(false);
        if (notifyAppIo)
        {
            await NotifyCoreAsync(config, position).ConfigureAwait(false);
        }
    }

    private async Task NotifyCoreAsync(PagoPaIntermediaryConfig config, PagoPaDebtPosition position)
    {
        if (string.Equals(position.GpdSyncStatus, GpdSyncStatuses.Published, StringComparison.Ordinal)
            && position.AppIoNotifiedAt is null
            && await notifier.NotifyAsync(config, position, CancellationToken.None).ConfigureAwait(false))
        {
            _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
        }
    }
}
