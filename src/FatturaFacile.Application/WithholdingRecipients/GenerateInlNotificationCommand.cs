// <copyright file="GenerateInlNotificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Prepares the preventive INL communication of an occasional worker.</summary>
public sealed record GenerateInlNotificationCommand : ICommand<RecipientInlNotificationDto>, ITransactionalRequest
{
    /// <summary>Gets the recipient.</summary>
    public Guid RecipientId { get; init; }

    /// <summary>Gets the first day of work.</summary>
    public DateOnly? WorkStartDate { get; init; }

    /// <summary>Gets the last day of work.</summary>
    public DateOnly? WorkEndDate { get; init; }

    /// <summary>Gets the activity.</summary>
    public string? ActivityDescription { get; init; }

    /// <summary>Gets the place of work.</summary>
    public string? WorkPlace { get; init; }

    /// <summary>Gets the expected compensation.</summary>
    public decimal? EstimatedCompensation { get; init; }
}
