// <copyright file="GetCustomsAssessmentFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Customs.Documents;
using FatturaFacile.Domain.Customs;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Handles <see cref="GetCustomsAssessmentFileQuery"/>.</summary>
/// <param name="presenter">The decisions.</param>
/// <param name="archive">The archive.</param>
/// <param name="renderer">The PDF renderer.</param>
public sealed class GetCustomsAssessmentFileQueryHandler(CustomsAssessmentPresenter presenter, CustomsAssessmentArchive archive, CustomsAssessmentRenderer renderer)
    : IRequestHandler<GetCustomsAssessmentFileQuery, CustomsFile>
{
    /// <inheritdoc/>
    public Task<CustomsFile> Handle(GetCustomsAssessmentFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsFile> HandleCoreAsync(GetCustomsAssessmentFileQuery request, CancellationToken cancellationToken)
    {
        var decision = await presenter.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var name = string.Create(CultureInfo.InvariantCulture, $"{decision.Mrn}_v{decision.Version}");
        if (request.Kind == CustomsAssessmentFileKind.Pdf)
        {
            var pdf = decision.PdfPath is null
                ? await renderer.RenderAsync(decision, cancellationToken).ConfigureAwait(false)
                : await archive.ReadAsync(decision.PdfPath, cancellationToken).ConfigureAwait(false);
            return new CustomsFile(pdf, "application/pdf", name + ".pdf");
        }

        var path = request.Kind == CustomsAssessmentFileKind.SignedXml ? decision.EnvelopePath : decision.XmlPath;
        return new CustomsFile(await archive.ReadAsync(path, cancellationToken).ConfigureAwait(false), "application/xml", name + ".xml");
    }
}
