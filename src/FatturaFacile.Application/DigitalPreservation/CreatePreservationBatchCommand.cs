// <copyright file="CreatePreservationBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Opens a batch: the documents of the period are copied into the vault of a new preservation package.</summary>
/// <param name="DocumentCategory">The class of documents the batch keeps.</param>
/// <param name="PeriodFrom">The first day of the period.</param>
/// <param name="PeriodTo">The last day of the period.</param>
/// <param name="Jurisdiction">The regime; the country of the company when missing.</param>
public sealed record CreatePreservationBatchCommand(string? DocumentCategory, DateOnly? PeriodFrom, DateOnly? PeriodTo, string? Jurisdiction)
    : ICommand<PreservationBatchDto>, ITransactionalRequest;
