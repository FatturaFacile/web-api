// <copyright file="IssueItalianVatCuCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Issues the certifications of a year, only when every one validates.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record IssueItalianVatCuCommand(int Year) : ICommand<IReadOnlyList<ItalianVatCuDto>>, ITransactionalRequest;
