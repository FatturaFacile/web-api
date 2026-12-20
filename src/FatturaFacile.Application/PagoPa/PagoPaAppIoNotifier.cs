// <copyright file="PagoPaAppIoNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.PagoPa.Gateways;
using FatturaFacile.Domain.PagoPaEbillHub;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Tells a debtor about a published payment notice with a message on the App IO.</summary>
/// <param name="gateways">The PagoPA gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="logger">The logger.</param>
public sealed partial class PagoPaAppIoNotifier(IPagoPaGatewayResolver gateways, ISecretProtector secrets, ILogger<PagoPaAppIoNotifier> logger)
{
    /// <summary>The subject of the message; the debtors are Italian citizens, so the App IO shows them Italian text.</summary>
    private const string Subject = "Avviso di pagamento pagoPA";

    /// <summary>The text of the message: the reason, the amount in euro and the number of the notice.</summary>
    private const string Body = "Hai un avviso di pagamento pagoPA da regolare.\n\nCausale: {0}\n\nImporto: {1} euro.\n\nCodice avviso: {2}\n\nPuoi pagarlo dall'app IO o presso i canali abilitati a pagoPA.";

    /// <summary>
    /// Sends the message when the configuration has a service and a key on the App IO and the debtor has a fiscal code; the caller saves.
    /// A refusal of the App IO is logged and never stops the caller.
    /// </summary>
    /// <param name="config">The configuration of the creditor.</param>
    /// <param name="position">The tracked debt position.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the debtor was told.</returns>
    public Task<bool> NotifyAsync(PagoPaIntermediaryConfig config, PagoPaDebtPosition position, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(position);
        return NotifyCoreAsync(config, position, cancellationToken);
    }

    [LoggerMessage(EventId = 11203, Level = LogLevel.Warning, Message = "The App IO message of the debt position {DebtPositionId} was not sent")]
    private static partial void LogFailure(ILogger logger, Exception exception, Guid debtPositionId);

    private static bool CanNotify(PagoPaIntermediaryConfig config, PagoPaDebtPosition position) =>
        !string.IsNullOrWhiteSpace(config.AppIoServiceId)
        && !string.IsNullOrEmpty(config.AppIoApiKey)
        && position.DebtorFiscalCode is { } fiscalCode
        && PagoPaPatterns.PersonFiscalCode.IsMatch(fiscalCode);

    private static PagoPaAppIoMessage Message(PagoPaIntermediaryConfig config, PagoPaDebtPosition position)
    {
        var euros = (position.AmountCents / 100m).ToString("0.00", CultureInfo.InvariantCulture);
        var markdown = string.Format(CultureInfo.InvariantCulture, Body, position.Causale ?? position.DebtorFullName, euros, position.NoticeNumber);
        return new PagoPaAppIoMessage(position.DebtorFiscalCode!.ToUpperInvariant(), config.AppIoServiceId!, Subject, markdown, position.NoticeNumber, position.AmountCents, position.DueDate);
    }

    private async Task<bool> NotifyCoreAsync(PagoPaIntermediaryConfig config, PagoPaDebtPosition position, CancellationToken cancellationToken)
    {
        if (!CanNotify(config, position))
        {
            return false;
        }

        try
        {
            var receipt = await gateways.For(config.Provider)
                .NotifyAppIoAsync(PagoPaConfigConnection.Target(config, secrets), Message(config, position), cancellationToken)
                .ConfigureAwait(false);
            position.AppIoMessageId = receipt.MessageId;
            position.AppIoNotifiedAt = receipt.SentAt;
            return true;
        }
        catch (PagoPaGatewayException exception)
        {
            LogFailure(logger, exception, position.Id);
            return false;
        }
    }
}
