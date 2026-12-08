// <copyright file="EvaluateItalianVatExporterPlafondCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Computes the plafond and raises the splafonamento when it is exceeded.
/// </summary>
/// <param name="Mode">The mode.</param>
/// <param name="AsOf">The date.</param>
public sealed record EvaluateItalianVatExporterPlafondCommand(string? Mode, DateOnly? AsOf)
    : ICommand<ItalianVatExporterPlafondDto>, ITransactionalRequest, IItalianVatExporterPlafondRequest;
