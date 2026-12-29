// <copyright file="ExportProcessingRegisterPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="ExportProcessingRegisterPdfQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="documents">The documents.</param>
public sealed class ExportProcessingRegisterPdfQueryHandler(
    AssociationCapabilityGate gate,
    PrivacyDocuments documents)
    : IRequestHandler<ExportProcessingRegisterPdfQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(ExportProcessingRegisterPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var register = await documents.RegisterAsync(cancellationToken).ConfigureAwait(false);
        List<string> lines = [.. MeetingLetters.Wrap(register.Warning), string.Empty, .. MeetingLetters.Wrap(register.Controller.Name), string.Empty];
        lines.AddRange(MeetingLetters.Wrap(string.Join(" | ", register.Headers)));
        foreach (var row in register.Rows)
        {
            lines.Add(string.Empty);
            lines.AddRange(MeetingLetters.Wrap(string.Join(" | ", row)));
        }

        return new AssociationFileDto(SimplePdfWriter.Write(register.Title, lines), "application/pdf", "processing-register.pdf");
    }
}
