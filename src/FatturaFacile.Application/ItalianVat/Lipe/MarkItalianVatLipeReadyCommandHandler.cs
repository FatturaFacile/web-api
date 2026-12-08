// <copyright file="MarkItalianVatLipeReadyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.ItalianVat;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The file must be valid, signed on its current content and balanced with the ledger.
/// </summary>
/// <param name="store">The store.</param>
public sealed class MarkItalianVatLipeReadyCommandHandler(ItalianVatLipeStore store) : IRequestHandler<MarkItalianVatLipeReadyCommand, ItalianVatLipeDto>
{
    /// <inheritdoc />
    public Task<ItalianVatLipeDto> Handle(MarkItalianVatLipeReadyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatLipeDto> HandleCoreAsync(MarkItalianVatLipeReadyCommand command, CancellationToken cancellationToken)
    {
        var communication = await store.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await store.RefreshAsync(communication, cancellationToken).ConfigureAwait(false);

        List<string> problems = [];
        if (ItalianVatJson.Read<List<string>>(communication.XsdErrorsJson).Count > 0)
        {
            problems.Add("schema");
        }

        var digest = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(communication.XmlContent ?? string.Empty)));
        if (!string.Equals(communication.SignatureStatus, ItalianVatLipeStatuses.FileSigned, StringComparison.Ordinal)
            || !string.Equals(communication.SignatureDigest, digest, StringComparison.Ordinal))
        {
            problems.Add("signature");
        }

        if (!string.Equals(communication.ReconciliationStatus, ItalianVatLipeStatuses.Balanced, StringComparison.Ordinal))
        {
            problems.Add("reconciliation");
        }

        if (problems.Count > 0)
        {
            throw ItalianVatRefusals.LipeNotReady(string.Join(',', problems));
        }

        communication.MarkReady();
        await store.SaveAsync(communication, cancellationToken).ConfigureAwait(false);
        return ItalianVatLipePresenter.Present(communication);
    }
}
