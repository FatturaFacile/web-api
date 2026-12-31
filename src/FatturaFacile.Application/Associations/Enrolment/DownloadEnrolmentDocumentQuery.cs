// <copyright file="DownloadEnrolmentDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Downloads a template of a public form.</summary>
/// <param name="Token">The public token.</param>
/// <param name="DocumentId">The document.</param>
public sealed record DownloadEnrolmentDocumentQuery(string Token, Guid DocumentId) : IRequest<AssociationFileDto>;
