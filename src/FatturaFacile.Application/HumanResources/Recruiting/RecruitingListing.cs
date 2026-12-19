// <copyright file="RecruitingListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The columns of the recruiting lists a grid can sort and filter by.</summary>
public static class RecruitingListing
{
    /// <summary>Gets the columns of the job postings.</summary>
    public static GridColumnMap<JobPosting> Postings { get; } = new GridColumnMap<JobPosting>()
        .Add("id", x => x.Id)
        .Add("title", x => x.Title)
        .Add("status", x => x.Status)
        .Add("employment_type", x => x.EmploymentType)
        .Add("opens_on", x => x.OpensOn)
        .Add("closes_on", x => x.ClosesOn)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the job applications; the personal data are stored protected, so they cannot be sorted.</summary>
    public static GridColumnMap<JobApplication> Applications { get; } = new GridColumnMap<JobApplication>()
        .Add("id", x => x.Id)
        .Add("job_posting_id", x => x.JobPostingId)
        .Add("pipeline_stage_id", x => x.PipelineStageId)
        .Add("status", x => x.Status)
        .Add("source", x => x.Source)
        .Add("retention_until", x => x.RetentionUntil)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the job openings.</summary>
    public static GridColumnMap<JobOpening> Openings { get; } = new GridColumnMap<JobOpening>()
        .Add("id", x => x.Id)
        .Add("reference", x => x.Reference)
        .Add("status", x => x.Status)
        .Add("employment_type", x => x.EmploymentType)
        .Add("location_site", x => x.LocationSite)
        .Add("department_id", x => x.DepartmentId)
        .Add("position_id", x => x.PositionId)
        .Add("published_at", x => x.PublishedAt)
        .Add("closes_at", x => x.ClosesAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the candidate application list.</summary>
    public static GridColumnMap<CandidateApplication> Candidates { get; } = new GridColumnMap<CandidateApplication>()
        .Add("id", x => x.Id)
        .Add("reference", x => x.Reference)
        .Add("job_opening_id", x => x.JobOpeningId)
        .Add("stage", x => x.Stage)
        .Add("source", x => x.Source)
        .Add("privacy_consent_expires_at", x => x.PrivacyConsentExpiresAt)
        .Add("created_at", x => x.CreatedAt);
}
