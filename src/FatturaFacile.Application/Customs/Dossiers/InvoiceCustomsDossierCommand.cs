// <copyright file="InvoiceCustomsDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Bills the revenue of a dossier not yet billed as one invoice.</summary>
public sealed record InvoiceCustomsDossierCommand : ICommand<CustomsDossierInvoiceDto>, ITransactionalRequest
{
    /// <summary>Gets the dossier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the date of the invoice.</summary>
    public Optional<DateOnly?> Date { get; init; }
}
