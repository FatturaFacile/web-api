// <copyright file="DownloadEnrolmentUploadQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Downloads a document uploaded with an application.</summary>
/// <param name="Id">The upload.</param>
public sealed record DownloadEnrolmentUploadQuery(
    Guid Id) : IRequest<AssociationFileDto>;
