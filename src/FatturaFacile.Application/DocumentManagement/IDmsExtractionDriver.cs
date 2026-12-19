// <copyright file="IDmsExtractionDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Proposes the fields of a document from its text; the drivers run inside the application and never send the text elsewhere.</summary>
public interface IDmsExtractionDriver
{
    /// <summary>Reads the fields of a text.</summary>
    /// <param name="text">The recognised text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposed fields.</returns>
    public Task<DmsExtractionProposal> ProposeAsync(string text, CancellationToken cancellationToken);
}
