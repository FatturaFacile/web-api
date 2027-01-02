// <copyright file="RegistryImportMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>Reads back the stored content of an import.</summary>
public static class RegistryImportMapping
{
    /// <summary>Gets the counts of a batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <returns>The counts.</returns>
    public static RegistryImportSummaryDto Summary(AssociationImportBatch batch)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return JsonSerializer.Deserialize<RegistryImportSummaryDto>(batch.SummaryJson)!;
    }

    /// <summary>Gets the rows of a batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="protector">The protector of personal data.</param>
    /// <returns>The rows; empty once the import was applied.</returns>
    public static IReadOnlyList<RegistryImportRowDto> Rows(AssociationImportBatch batch, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(protector);
        return batch.RowsProtected is { } sealedRows
            ? JsonSerializer.Deserialize<RegistryImportRowDto[]>(protector.Unprotect(sealedRows)) ?? []
            : [];
    }
}
