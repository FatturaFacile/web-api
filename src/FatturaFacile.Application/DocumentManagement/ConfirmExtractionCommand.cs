// <copyright file="ConfirmExtractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Confirms the fields of an extraction, as proposed or as a person corrected them.</summary>
/// <param name="Id">The extraction.</param>
/// <param name="Fields">The confirmed fields, by name.</param>
public sealed record ConfirmExtractionCommand(Guid Id, IReadOnlyDictionary<string, string?>? Fields) : ICommand<DmsExtractionDto>, ITransactionalRequest;
