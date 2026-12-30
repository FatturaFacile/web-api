// <copyright file="SaveRecipientCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Records the annual declaration of an agent.</summary>
public sealed record SaveRecipientCertificateCommand : ICommand<RecipientCertificateDto>, ITransactionalRequest
{
    /// <summary>Gets the recipient.</summary>
    public Guid RecipientId { get; init; }

    /// <summary>Gets the year.</summary>
    public int? FiscalYear { get; init; }

    /// <summary>Gets the day of receipt.</summary>
    public DateOnly? ReceivedOn { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets the PEC message identifier.</summary>
    public string? PecMessageId { get; init; }

    /// <summary>Gets the PEC archive reference.</summary>
    public string? PecArchiveReference { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
