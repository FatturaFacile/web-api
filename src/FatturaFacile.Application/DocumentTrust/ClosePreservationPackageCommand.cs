// <copyright file="ClosePreservationPackageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Closes an open package: its manifest is written and sealed with a SHA-256 and its retention starts.</summary>
/// <param name="Id">The package.</param>
public sealed record ClosePreservationPackageCommand(Guid Id) : ICommand<PreservationPackageDto>, ITransactionalRequest;
