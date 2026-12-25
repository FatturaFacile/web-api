// <copyright file="UploadCustomsAssessmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Archives an uploaded decision file.</summary>
/// <param name="Xml">The decision, or the signed message that carries it.</param>
/// <param name="Pdf">Its PDF.</param>
public sealed record UploadCustomsAssessmentCommand(ReadOnlyMemory<byte> Xml, ReadOnlyMemory<byte>? Pdf) : ICommand<CustomsUploadedAssessmentDto>
{
    /// <summary>The largest XML file.</summary>
    public const int MaxXmlBytes = 4096 * 1024;

    /// <summary>The largest PDF file.</summary>
    public const int MaxPdfBytes = 20480 * 1024;
}
