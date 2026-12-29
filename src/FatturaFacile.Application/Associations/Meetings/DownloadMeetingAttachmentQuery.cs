// <copyright file="DownloadMeetingAttachmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Downloads a file attached to a meeting.</summary>
/// <param name="Id">The attachment.</param>
public sealed record DownloadMeetingAttachmentQuery(Guid Id) : IRequest<AssociationFileDto>;
