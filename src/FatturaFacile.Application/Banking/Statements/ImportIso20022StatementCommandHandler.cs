// <copyright file="ImportIso20022StatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="ImportIso20022StatementCommand"/>: the statement is stored and, unless asked otherwise, reconciled; the
/// response is a summary of the import.
/// </summary>
/// <param name="importer">The statement importer.</param>
public sealed class ImportIso20022StatementCommandHandler(BankStatementImporter importer)
    : IRequestHandler<ImportIso20022StatementCommand, Iso20022ImportDto>
{
    /// <inheritdoc/>
    public Task<Iso20022ImportDto> Handle(ImportIso20022StatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Iso20022ImportDto> HandleCoreAsync(ImportIso20022StatementCommand command, CancellationToken cancellationToken)
    {
        var imported = await importer.ImportAsync(command.Content!, BankStatementUpload.ShouldReconcile(command), cancellationToken).ConfigureAwait(false);
        var statement = imported.Statement;
        return new Iso20022ImportDto(
            statement.Id,
            statement.SourceFormat,
            statement.AccountIban,
            statement.Currency,
            statement.StatementDate,
            statement.OpeningBalance,
            statement.ClosingBalance,
            statement.TotalEntries,
            imported.Duplicates,
            imported.Reconciled);
    }
}
