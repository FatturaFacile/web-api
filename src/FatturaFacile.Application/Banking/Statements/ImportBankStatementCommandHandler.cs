// <copyright file="ImportBankStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="ImportBankStatementCommand"/>: the statement is stored and, unless asked otherwise, reconciled; the response
/// is the statement with its lines.
/// </summary>
/// <param name="importer">The statement importer.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class ImportBankStatementCommandHandler(BankStatementImporter importer, BankStatementAssembler assembler)
    : IRequestHandler<ImportBankStatementCommand, BankStatementDto>
{
    /// <inheritdoc/>
    public Task<BankStatementDto> Handle(ImportBankStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BankStatementDto> HandleCoreAsync(ImportBankStatementCommand command, CancellationToken cancellationToken)
    {
        var imported = await importer.ImportAsync(command.Content!, BankStatementUpload.ShouldReconcile(command), cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(imported.Statement, cancellationToken).ConfigureAwait(false);
    }
}
