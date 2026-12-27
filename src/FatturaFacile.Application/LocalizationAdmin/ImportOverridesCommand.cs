// <copyright file="ImportOverridesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Imports a JSON, XLIFF or CSV file of company texts.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The content.</param>
/// <param name="Format">The format, taken from the extension when omitted.</param>
/// <param name="DryRun">Preview only.</param>
/// <param name="AcknowledgeFiscalWarning">Accepts changing fiscal labels.</param>
/// <param name="Strict">Refuses the whole file when a row is refused.</param>
public sealed record ImportOverridesCommand(string? FileName, ReadOnlyMemory<byte> Content, string? Format, bool DryRun, bool AcknowledgeFiscalWarning, bool Strict) : IRequest<OverrideImportDto>;
