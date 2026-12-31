// <copyright file="SyncLex398InvoicesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Copies into the register the posted invoices of a year not yet recorded.</summary>
/// <param name="Year">The year.</param>
public sealed record SyncLex398InvoicesCommand(int Year) : IRequest<Lex398SyncResultDto>;
