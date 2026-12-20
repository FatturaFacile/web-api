// <copyright file="UploadPrintLogoCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Stores a logo for the letterhead profiles of the company (an addition to the Laravel contract, which had no upload).</summary>
/// <param name="FileName">The name the client gave the file.</param>
/// <param name="Content">The bytes of the file.</param>
public sealed record UploadPrintLogoCommand(string? FileName, ReadOnlyMemory<byte> Content) : ICommand<PrintLogoDto>;
