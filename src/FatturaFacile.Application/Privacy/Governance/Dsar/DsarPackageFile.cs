// <copyright file="DsarPackageFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// The portable data package of a request, ready to download.
/// </summary>
/// <param name="Content">The ZIP content.</param>
/// <param name="FileName">The suggested file name.</param>
[SuppressMessage("Design", "CA1819:Properties should not return arrays", Justification = "The binary payload of a generated file.")]
public sealed record DsarPackageFile(byte[] Content, string FileName);
