// <copyright file="GetAppointmentPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>The letter of appointment of a processor, a data protection officer or an authorized person.</summary>
/// <param name="SubjectId">The appointed subject.</param>
public sealed record GetAppointmentPdfQuery(Guid SubjectId) : IRequest<AssociationFileDto>;
