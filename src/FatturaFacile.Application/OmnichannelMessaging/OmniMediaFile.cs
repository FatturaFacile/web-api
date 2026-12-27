// <copyright file="OmniMediaFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A document to download.</summary>
/// <param name="Content">The bytes.</param>
/// <param name="FileName">The file name.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "Binary content passed to the response.")]
public sealed record OmniMediaFile(byte[] Content, string FileName);
