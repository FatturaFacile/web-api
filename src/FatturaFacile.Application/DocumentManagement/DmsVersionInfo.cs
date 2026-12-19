// <copyright file="DmsVersionInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The comment and origin of a new version of a document.</summary>
/// <param name="Comment">The comment of the upload.</param>
/// <param name="Source">Where the version came from, see <see cref="Domain.DocumentManagement.DmsSources"/>.</param>
/// <param name="AttachmentId">The attachment the version was imported from.</param>
/// <param name="CaptureMetadataJson">The JSON of the capture corrections.</param>
public sealed record DmsVersionInfo(string? Comment, string Source, Guid? AttachmentId = null, string? CaptureMetadataJson = null);
