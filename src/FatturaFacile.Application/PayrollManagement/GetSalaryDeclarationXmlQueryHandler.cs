// <copyright file="GetSalaryDeclarationXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetSalaryDeclarationXmlQuery"/>.</summary>
/// <param name="declarations">The salary declarations.</param>
public sealed class GetSalaryDeclarationXmlQueryHandler(SalaryDeclarations declarations) : IRequestHandler<GetSalaryDeclarationXmlQuery, PayrollDownloadFile>
{
    /// <inheritdoc/>
    public Task<PayrollDownloadFile> Handle(GetSalaryDeclarationXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollDownloadFile> HandleCoreAsync(GetSalaryDeclarationXmlQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var declaration = await declarations.BuildAsync(year, request.Version ?? SalaryDeclarationVersions.Default, cancellationToken).ConfigureAwait(false);
        return new PayrollDownloadFile(
            string.Create(CultureInfo.InvariantCulture, $"salary-declaration-{year}.xml"),
            "application/xml; charset=utf-8",
            SalaryDeclarationXml.ToBytes(declaration));
    }
}
