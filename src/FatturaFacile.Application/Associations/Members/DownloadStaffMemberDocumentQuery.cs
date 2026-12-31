// <copyright file="DownloadStaffMemberDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Downloads a document of a person, on behalf of the staff.</summary>
/// <param name="Id">The document.</param>
public sealed record DownloadStaffMemberDocumentQuery(Guid Id) : IRequest<AssociationFileDto>;
