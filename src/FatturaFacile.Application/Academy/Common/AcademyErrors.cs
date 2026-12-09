// <copyright file="AcademyErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Academy.Common;

/// <summary>
/// The problems of the Academy.
/// </summary>
public static class AcademyErrors
{
    /// <summary>No certificate has the code.</summary>
    public const string CertificateNotFound = "academy_certificate_not_found";

    /// <summary>The caller has no certificate for the track.</summary>
    public const string TrackNotCompleted = "academy_track_not_completed";

    /// <summary>No help article matches the route.</summary>
    public const string HelpNotFound = "academy_help_not_found";

    /// <summary>The learning track does not exist.</summary>
    public const string TrackNotFound = "academy_track_not_found";

    /// <summary>The mission does not exist.</summary>
    public const string MissionNotFound = "academy_mission_not_found";

    /// <summary>The caller has not started the mission.</summary>
    public const string MissionNotStarted = "academy_mission_not_started";

    /// <summary>The mission works on ERP data and the tenant is not a sandbox.</summary>
    public const string SandboxRequired = "academy_sandbox_required";

    /// <summary>The cohort does not exist.</summary>
    public const string CohortNotFound = "academy_cohort_not_found";

    /// <summary>The caller is neither the teacher nor an administrator.</summary>
    public const string TeacherOnly = "academy_cohort_teacher_only";

    /// <summary>Builds the unknown certificate problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Certificate() => NotFound(CertificateNotFound, "Certificate not found.");

    /// <summary>Builds the missing certificate problem of a track.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotCompleted() => NotFound(TrackNotCompleted, "The track is not completed.");

    /// <summary>Builds the missing help problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Help() => NotFound(HelpNotFound, "There is no help article for this route.");

    /// <summary>Builds the unknown track problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Track() => NotFound(TrackNotFound, "Learning track not found.");

    /// <summary>Builds the unknown mission problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Mission() => NotFound(MissionNotFound, "Mission not found.");

    /// <summary>Builds the mission not started problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotStarted() => NotFound(MissionNotStarted, "The mission has not been started.");

    /// <summary>Builds the unknown cohort problem.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Cohort() => NotFound(CohortNotFound, "Classroom cohort not found.");

    /// <summary>Builds the sandbox required problem.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Sandbox() => new(SandboxRequired, "This mission can be started only in a Demo / Sandbox tenant.");

    /// <summary>Builds the dashboard refusal.</summary>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException Teacher() => new(TeacherOnly, "Only the teacher of the cohort can see its dashboard.");

    private static EntityNotFoundException NotFound(string code, string message) => new(code, message, parameters: null);
}
