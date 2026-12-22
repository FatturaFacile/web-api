// <copyright file="RecordSdiNotificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Records a receipt of SDI about a self-invoice (Laravel "handleNotification").</summary>
public sealed record RecordSdiNotificationCommand : ICommand<SelfInvoiceDto>, ITransactionalRequest
{
    /// <summary>Gets the self-invoice.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the receipt code (NS, RC, MC, NE, DT, AT or MT).</summary>
    public string? NotificationType { get; init; }

    /// <summary>Gets the identifier SDI gave to the transmission.</summary>
    public string? SdiIdentificativo { get; init; }

    /// <summary>Gets the code of the error of a rejection.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the description of the error of a rejection.</summary>
    public string? ErrorDescription { get; init; }

    /// <summary>Gets the raw receipt, kept in the history.</summary>
    public string? RawPayload { get; init; }

    /// <summary>Gets a value indicating whether the answer carries the file.</summary>
    public bool IncludeXml { get; init; }
}
