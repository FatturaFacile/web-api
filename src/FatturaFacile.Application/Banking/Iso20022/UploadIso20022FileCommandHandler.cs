// <copyright file="UploadIso20022FileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Handles <see cref="UploadIso20022FileCommand"/>: the kind of the file is detected, a statement goes through the statement
/// importer of the camt import, a status report is summarised and a credit transfer initiation is refused.
/// </summary>
/// <param name="importer">The statement importer.</param>
/// <param name="assembler">The statement assembler.</param>
public sealed class UploadIso20022FileCommandHandler(BankStatementImporter importer, BankStatementAssembler assembler)
    : IRequestHandler<UploadIso20022FileCommand, Iso20022UploadDto>
{
    /// <summary>
    /// The kind of an upload that stored a statement.
    /// </summary>
    public const string StatementType = "statement";

    /// <summary>
    /// The kind of an upload that was summarised as a status report.
    /// </summary>
    public const string StatusReportType = "status_report";

    /// <summary>
    /// The problem code of a pain.001 file.
    /// </summary>
    public const string PaymentInitiationCode = "payment_initiation_file";

    /// <inheritdoc/>
    public Task<Iso20022UploadDto> Handle(UploadIso20022FileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Iso20022UploadDto> HandleCoreAsync(UploadIso20022FileCommand command, CancellationToken cancellationToken)
    {
        var type = Iso20022FileDetector.Detect(command.Content!);
        if (type == Iso20022FileType.StatusReport)
        {
            return new Iso20022UploadDto(StatusReportType, Statement: null, StatusReport: Pain002Reader.Parse(command.Content!));
        }

        if (type == Iso20022FileType.PaymentInitiation)
        {
            throw new BusinessRuleViolationException(PaymentInitiationCode, "A pain.001 credit transfer file cannot be uploaded: only camt.053, camt.054 and pain.002 files are accepted.");
        }

        var imported = await importer.ImportAsync(command.Content!, BankStatementUpload.ShouldReconcile(command), cancellationToken).ConfigureAwait(false);
        var statement = await assembler.AssembleAsync(imported.Statement, cancellationToken).ConfigureAwait(false);
        return new Iso20022UploadDto(StatementType, statement, StatusReport: null);
    }
}
