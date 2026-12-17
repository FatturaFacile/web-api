// <copyright file="DeleteRcaAnalysisCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Removes an analysis that no action refers to.</summary>
/// <param name="Id">The analysis.</param>
public sealed record DeleteRcaAnalysisCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
