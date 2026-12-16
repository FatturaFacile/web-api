// <copyright file="MarkBrokenPromisesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>Marks as broken every pending promise whose day has passed.</summary>
public sealed record MarkBrokenPromisesCommand : ICommand<MarkedPromisesDto>, ITransactionalRequest;
