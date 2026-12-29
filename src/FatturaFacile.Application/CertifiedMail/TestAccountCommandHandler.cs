// <copyright file="TestAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="TestAccountCommand"/>.
/// </summary>
/// <param name="accounts">The mailboxes.</param>
/// <param name="connector">The connector.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TestAccountCommandHandler(
    IRepository<CertifiedMailAccount> accounts,
    ICertifiedMailConnector connector,
    ISecretProtector secrets,
    IUnitOfWork unitOfWork)
    : IRequestHandler<TestAccountCommand, ConnectionTestResult>
{
    /// <inheritdoc/>
    public Task<ConnectionTestResult> Handle(TestAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConnectionTestResult> HandleCoreAsync(TestAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.AccountNotFound();
        ConnectionTestResult result;
#pragma warning disable CA1031 // Any connector failure is reported on the mailbox.
        try
        {
            var check = await connector.TestAsync(MailboxSettingsFactory.Create(account, secrets), cancellationToken).ConfigureAwait(false);
            result = new ConnectionTestResult(Ok: true, "connection_ok", check.Details);
        }
        catch (CertifiedMailConnectionException exception)
        {
            result = new ConnectionTestResult(Ok: false, exception.Message, new Dictionary<string, object?>(StringComparer.Ordinal));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            result = new ConnectionTestResult(Ok: false, "connection_unreachable", new Dictionary<string, object?>(StringComparer.Ordinal));
        }
#pragma warning restore CA1031

        account.ConnectionStatus = result.Ok ? CertifiedMailVocabulary.ConnectionOk : CertifiedMailVocabulary.ConnectionFailed;
        account.LastError = result.Ok ? null : result.MessageKey;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
