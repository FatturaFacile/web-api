// <copyright file="RemittanceFileWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.CollectionRemittances.Files;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Generates the files of a remittance and keeps them in the private store.</summary>
/// <param name="company">The company.</param>
/// <param name="store">The private file store.</param>
/// <param name="time">The clock.</param>
public sealed class RemittanceFileWriter(CollectionCompany company, ITreasuryFileStore store, TimeProvider time)
{
    /// <summary>Writes the files, records their paths on the remittance and marks a validated one as generated.</summary>
    /// <param name="batch">The remittance.</param>
    /// <param name="account">The bank account.</param>
    /// <param name="lines">The receivables.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the files are stored.</returns>
    public Task WriteAsync(CollectionRemittanceBatch batch, BankAccount account, IReadOnlyList<RemittanceLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(lines);
        return WriteCoreAsync(batch, account, lines, cancellationToken);
    }

    private async Task WriteCoreAsync(CollectionRemittanceBatch batch, BankAccount account, IReadOnlyList<RemittanceLine> lines, CancellationToken cancellationToken)
    {
        var (country, name) = await company.ReadAsync(cancellationToken).ConfigureAwait(false);
        var context = new RemittanceContext
        {
            BatchType = batch.BatchType,
            AccountingMode = batch.AccountingMode,
            BatchNumber = batch.BatchNumber,
            RemittanceDate = batch.RemittanceDate,
            ExecutionDate = batch.ExecutionDate,
            Currency = batch.Currency,
            CreditorName = name,
            CreditorIban = IbanValidator.Normalize(account.Iban),
            CreditorFiscalId = await company.FiscalIdAsync(cancellationToken).ConfigureAwait(false),
            CreditorBic = account.BicSwift,
            CreditorIdentifier = batch.CreditorIdentifier,
            SiaCode = batch.SiaCode,
            BankName = account.BankName,
            AdvancePercentage = batch.AdvancePercentage,
            AdvanceAmount = batch.AdvanceAmount,
            FactorName = batch.FactorName,
            FactorIban = IbanValidator.Normalize(batch.FactorIban),
            Pain008Version = batch.Pain008Version ?? "001.08",
            GeneratedAt = time.GetUtcNow().UtcDateTime,
        };

        var artifacts = RemittanceArtifacts.Generate(country, context, lines);
        foreach (var artifact in artifacts)
        {
            var path = $"collection-remittances/{batch.TenantId:N}/batches/{batch.Id:N}/{artifact.FileName}";
            var content = Encoding.UTF8.GetBytes(artifact.Content);
            await store.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
            if (string.Equals(artifact.Kind, "assifact", StringComparison.Ordinal))
            {
                batch.AssifactXmlFilePath = path;
            }
            else if (string.Equals(artifact.Kind, "fatturapa_cession", StringComparison.Ordinal))
            {
                batch.FatturapaCessionXmlPath = path;
            }
            else if (string.Equals(artifact.Kind, "cession_bordereau", StringComparison.Ordinal))
            {
                batch.CessionBordereauPath = path;
            }
        }

        // The first file is the one sent to the bank or to the factor.
        var main = artifacts[0];
        batch.GeneratedFilePath = $"collection-remittances/{batch.TenantId:N}/batches/{batch.Id:N}/{main.FileName}";
        batch.GeneratedFileName = main.FileName;
        batch.GeneratedFileSha256 = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(main.Content)));
        if (string.Equals(batch.Status, CollectionBatchStatuses.Validated, StringComparison.Ordinal))
        {
            batch.Status = CollectionBatchStatuses.FileGenerated;
        }
    }
}
