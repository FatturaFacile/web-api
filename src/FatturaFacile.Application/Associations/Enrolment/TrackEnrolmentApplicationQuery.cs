// <copyright file="TrackEnrolmentApplicationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Reads the state of an application with its tracking code.</summary>
/// <param name="Token">The public token.</param>
/// <param name="TrackingCode">The tracking code.</param>
public sealed record TrackEnrolmentApplicationQuery(string Token, string TrackingCode) : IRequest<EnrolmentTrackingDto>;
