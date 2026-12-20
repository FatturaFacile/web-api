// <copyright file="PreservationSealRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>What to seal: the files, the class they belong to and where they go.</summary>
/// <param name="DocumentClass">The class of document, one of <see cref="Domain.DocumentTrust.PreservationDocumentClasses"/>.</param>
/// <param name="PackageName">The name of the package opened when no package is given.</param>
/// <param name="PeriodFrom">The first day the documents cover.</param>
/// <param name="PeriodTo">The last day the documents cover.</param>
/// <param name="PackageId">The open package that takes the files; when it is absent a package is opened, filled and closed.</param>
/// <param name="FolderId">The folder of the document manager that also receives the files.</param>
/// <param name="Files">The files.</param>
public sealed record PreservationSealRequest(
    string DocumentClass,
    string PackageName,
    DateOnly? PeriodFrom,
    DateOnly? PeriodTo,
    Guid? PackageId,
    Guid? FolderId,
    IReadOnlyList<PreservationSealFile> Files);
