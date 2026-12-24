// <copyright file="CustomsAssessmentFileKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>A file of a decision.</summary>
public enum CustomsAssessmentFileKind
{
    /// <summary>The decision.</summary>
    Xml,

    /// <summary>The signed message.</summary>
    SignedXml,

    /// <summary>The PDF, or a readable copy when customs gave none.</summary>
    Pdf,
}
