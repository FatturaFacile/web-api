// <copyright file="AddPreservationItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Adds the current file of a document of the document manager to an open package.</summary>
/// <param name="PackageId">The package.</param>
/// <param name="SourceId">The document of the document manager.</param>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="CounterpartName">The name of the counterpart.</param>
/// <param name="CounterpartVatNumber">The VAT number of the counterpart.</param>
public sealed record AddPreservationItemCommand(
    Guid PackageId,
    Guid? SourceId,
    DateOnly? DocumentDate,
    string? DocumentNumber,
    string? CounterpartName,
    string? CounterpartVatNumber) : ICommand<PreservationItemDto>, ITransactionalRequest;
