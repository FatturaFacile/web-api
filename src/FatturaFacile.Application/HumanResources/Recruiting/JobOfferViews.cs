// <copyright file="JobOfferViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Builds the views of job offers.</summary>
public static class JobOfferViews
{
    /// <summary>Shows a job offer.</summary>
    /// <param name="offer">The offer.</param>
    /// <returns>The offer as the API shows it.</returns>
    public static JobOfferDto OfferOf(JobOffer offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        return new JobOfferDto
        {
            Id = offer.Id,
            ApplicationId = offer.ApplicationId,
            ProposedSalary = Math.Round(offer.ProposedSalary, 2, MidpointRounding.AwayFromZero),
            Currency = offer.Currency,
            StartDate = offer.StartDate,
            EmploymentType = offer.EmploymentType,
            ContractType = offer.ContractType,
            WeeklyHours = Math.Round(offer.WeeklyHours, 2, MidpointRounding.AwayFromZero),
            ProbationMonths = offer.ProbationMonths,
            ValidUntil = offer.ValidUntil,
            Status = offer.Status,
            SignatureStatus = offer.SignatureStatus,
            SignatureProvider = offer.SignatureProvider,
            SignatureExternalId = offer.SignatureExternalId,
            RenderedBody = offer.RenderedBody ?? string.Empty,
            SentAt = offer.SentAt,
            SignedAt = offer.SignedAt,
            DeclinedAt = offer.DeclinedAt,
            CreatedAt = offer.CreatedAt,
        };
    }
}
