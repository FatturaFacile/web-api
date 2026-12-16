// <copyright file="NoticeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>A dunning notice.</summary>
public sealed record NoticeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the kind: reminder or messa_in_mora.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the dunning level.</summary>
    public int Level { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer; <see langword="null"/> when the customer no longer exists.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the overdue amount.</summary>
    public decimal Principal { get; init; }

    /// <summary>Gets the interest.</summary>
    public decimal Interest { get; init; }

    /// <summary>Gets the fee.</summary>
    public decimal Fee { get; init; }

    /// <summary>Gets the total to pay.</summary>
    public decimal Total { get; init; }

    /// <summary>Gets the new due date.</summary>
    public DateOnly? NewDueDate { get; init; }

    /// <summary>Gets the date of issue.</summary>
    public DateOnly IssuedOn { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the language of the text.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the subject.</summary>
    public string Subject { get; init; } = string.Empty;

    /// <summary>Gets the text.</summary>
    public string? Body { get; init; }

    /// <summary>Gets the batch.</summary>
    public Guid? BatchId { get; init; }

    /// <summary>Gets the Message-ID of the certified e-mail.</summary>
    public string? PecMessageId { get; init; }

    /// <summary>Gets when the notice was sent.</summary>
    public DateTime? SentAt { get; init; }

    /// <summary>Gets the error of the last failed attempt.</summary>
    public string? Error { get; init; }

    /// <summary>Gets the number of delivery attempts.</summary>
    public int Attempts { get; init; }

    /// <summary>Gets the open item that carries the interest and fees charged with the notice.</summary>
    public Guid? ChargeReceivableItemId { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<NoticeLineDto> Lines { get; init; } = [];

    /// <summary>Gets the receipts.</summary>
    public IReadOnlyList<PecReceiptDto> Receipts { get; init; } = [];

    /// <summary>Gets a value indicating whether the PDF can be downloaded; it is rendered on demand, so always.</summary>
    public bool HasPdf { get; } = true;
}
