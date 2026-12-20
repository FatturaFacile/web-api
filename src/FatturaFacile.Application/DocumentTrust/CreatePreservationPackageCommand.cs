// <copyright file="CreatePreservationPackageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Opens a preservation package.</summary>
/// <param name="DocumentClass">The class of document the package keeps.</param>
/// <param name="Name">The name.</param>
/// <param name="PeriodFrom">The first day of the period.</param>
/// <param name="PeriodTo">The last day of the period.</param>
public sealed record CreatePreservationPackageCommand(string? DocumentClass, string? Name, DateOnly? PeriodFrom, DateOnly? PeriodTo)
    : ICommand<PreservationPackageDto>, ITransactionalRequest;
