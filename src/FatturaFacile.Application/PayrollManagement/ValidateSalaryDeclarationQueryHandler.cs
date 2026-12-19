// <copyright file="ValidateSalaryDeclarationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ValidateSalaryDeclarationQuery"/>.</summary>
/// <param name="declarations">The salary declarations.</param>
public sealed class ValidateSalaryDeclarationQueryHandler(SalaryDeclarations declarations) : IRequestHandler<ValidateSalaryDeclarationQuery, SalaryDeclarationValidationDto>
{
    /// <inheritdoc/>
    public Task<SalaryDeclarationValidationDto> Handle(ValidateSalaryDeclarationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalaryDeclarationValidationDto> HandleCoreAsync(ValidateSalaryDeclarationQuery request, CancellationToken cancellationToken)
    {
        var xml = request.Xml.Value;
        if (string.IsNullOrWhiteSpace(xml))
        {
            var declaration = await declarations.BuildAsync(request.Year.Value!.Value, request.Version.Value ?? SalaryDeclarationVersions.Default, cancellationToken).ConfigureAwait(false);
            xml = Encoding.UTF8.GetString(SalaryDeclarationXml.ToBytes(declaration));
        }

        return SalaryDeclarationChecker.Check(xml);
    }
}
