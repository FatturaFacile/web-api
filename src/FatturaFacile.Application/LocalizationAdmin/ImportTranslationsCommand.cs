// <copyright file="ImportTranslationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Imports a sheet as overrides of the company.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The bytes.</param>
/// <param name="DryRun">Preview only.</param>
public sealed record ImportTranslationsCommand(string? FileName, ReadOnlyMemory<byte> Content, bool DryRun) : IRequest<TranslationImportDto>;
