// <copyright file="DecideEnrolmentApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Approves or rejects an application.</summary>
/// <param name="Id">The application.</param>
/// <param name="Approved">Whether it is approved.</param>
/// <param name="Reference">The reference of the decision.</param>
/// <param name="Notes">The notes.</param>
public sealed record DecideEnrolmentApplicationCommand(
    Guid Id,
    bool Approved,
    string? Reference,
    string? Notes) : IRequest<EnrolmentApplicationDto>;
