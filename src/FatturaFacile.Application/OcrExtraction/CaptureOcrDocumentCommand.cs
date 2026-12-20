// <copyright file="CaptureOcrDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Files a picture or the pictures of the pages taken by a device and queues them for extraction.</summary>
/// <param name="File">The picture or PDF file; ignored when pages are sent.</param>
/// <param name="Pages">The pictures of the pages, which are joined into one PDF file.</param>
/// <param name="DocumentCategory">The kind of document; empty means a supplier invoice.</param>
/// <param name="ClientReference">The reference the device gave to the capture; sending it again returns the job that exists.</param>
/// <param name="CapturedAt">When the picture was taken.</param>
/// <param name="Device">The device that took the picture.</param>
public sealed record CaptureOcrDocumentCommand(
    DmsUpload? File,
    IReadOnlyList<DmsUpload>? Pages,
    string? DocumentCategory,
    string? ClientReference,
    DateTime? CapturedAt,
    string? Device)
    : ICommand<OcrJobDto>, ITransactionalRequest;
