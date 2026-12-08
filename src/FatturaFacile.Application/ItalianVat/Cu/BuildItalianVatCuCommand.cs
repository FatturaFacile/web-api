// <copyright file="BuildItalianVatCuCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Rebuilds the certifications of a year from the withholding register; issued ones are kept.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record BuildItalianVatCuCommand(int Year) : ICommand<IReadOnlyList<ItalianVatCuDto>>, ITransactionalRequest;
