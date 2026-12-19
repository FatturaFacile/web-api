// <copyright file="RejectExtractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Rejects the fields an extraction proposed.</summary>
/// <param name="Id">The extraction.</param>
public sealed record RejectExtractionCommand(Guid Id) : ICommand<DmsExtractionDto>, ITransactionalRequest;
