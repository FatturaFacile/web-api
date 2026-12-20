// <copyright file="IPrintCompanyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads the company and the brand printed on a document.</summary>
public interface IPrintCompanyReader
{
    /// <summary>Reads the company and the brand.</summary>
    /// <param name="letterheadProfileId">The letterhead profile of the template, or <see langword="null"/> for the default profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and the pictures; empty when no company is active.</returns>
    public Task<PrintCompanyData> ReadAsync(Guid? letterheadProfileId, CancellationToken cancellationToken);
}
