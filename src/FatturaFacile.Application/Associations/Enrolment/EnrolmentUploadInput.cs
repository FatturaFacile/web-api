// <copyright file="EnrolmentUploadInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>A file sent with an application.</summary>
/// <param name="FormDocumentId">The form document.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The content.</param>
public sealed record EnrolmentUploadInput(Guid FormDocumentId, string FileName, ReadOnlyMemory<byte> Content);
