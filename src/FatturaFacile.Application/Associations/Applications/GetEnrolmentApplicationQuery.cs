// <copyright file="GetEnrolmentApplicationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Shows an application with its documents.</summary>
/// <param name="Id">The application.</param>
public sealed record GetEnrolmentApplicationQuery(
    Guid Id) : IRequest<EnrolmentApplicationDto>;
