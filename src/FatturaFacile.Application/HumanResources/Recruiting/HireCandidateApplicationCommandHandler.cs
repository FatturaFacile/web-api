// <copyright file="HireCandidateApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Handles <see cref="HireCandidateApplicationCommand"/> through the ordinary employee hire: the terms come from the signed offer, the position and the department of
/// the opening. The audit ledger entry, the domain events and the stage e-mail are not ported.
/// </summary>
/// <param name="sender">Sends the employee hire.</param>
/// <param name="finder">Finds the application.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="openings">The job openings.</param>
/// <param name="positions">The positions.</param>
/// <param name="departments">The departments.</param>
/// <param name="employees">The employees.</param>
/// <param name="vacancy">Counts the vacant headcount.</param>
/// <param name="loader">Shows the application.</param>
/// <param name="openingLoader">Shows the opening.</param>
/// <param name="stages">Moves the application.</param>
/// <param name="onboarding">Starts the onboarding.</param>
/// <param name="protector">Reveals the personal data.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class HireCandidateApplicationCommandHandler(
    ISender sender,
    CandidateFinder finder,
    IRepository<CandidateApplication> applications,
    IRepository<JobOpening> openings,
    IRepository<Position> positions,
    IRepository<Department> departments,
    IRepository<Employee> employees,
    RecruitingVacancy vacancy,
    CandidateLoader loader,
    JobOpeningLoader openingLoader,
    CandidateStages stages,
    RecruitingOnboarding onboarding,
    ISecretProtector protector,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<HireCandidateApplicationCommand, CandidateHireDto>
{
    /// <inheritdoc/>
    public Task<CandidateHireDto> Handle(HireCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CandidateHireDto> HandleCoreAsync(HireCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await finder.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (application.HiredEmployeeId is not null || string.Equals(application.Stage, ApplicationStages.Hired, StringComparison.Ordinal))
        {
            throw CandidateErrors.AlreadyHired();
        }

        if (string.Equals(application.Stage, ApplicationStages.Rejected, StringComparison.Ordinal))
        {
            throw RecruitingOpeningErrors.OfferOfRejectedApplication();
        }

        var offer = (await loader.OffersAsync(application.Id, cancellationToken).ConfigureAwait(false))
            .Where(x => string.Equals(x.Status, OfferStatuses.SignedByCandidate, StringComparison.Ordinal))
            .OrderByDescending(x => x.SignedAt)
            .FirstOrDefault() ?? throw CandidateErrors.OfferNotSigned();
        var opening = await openings.GetByIdAsync(application.JobOpeningId, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        if (!JobOpeningStatuses.Open.Contains(opening.Status, StringComparer.Ordinal))
        {
            throw RecruitingOpeningErrors.OpeningNotOpen();
        }

        var position = await positions.GetByIdAsync(opening.PositionId, cancellationToken).ConfigureAwait(false);
        if (position is null || JobOpeningTexts.Remaining(opening) < 1 || await vacancy.AvailableAsync(position.Id, opening.Id, cancellationToken).ConfigureAwait(false) < 1)
        {
            throw RecruitingOpeningErrors.NoVacancy();
        }

        var department = position.DepartmentId is { } departmentId ? await departments.GetByIdAsync(departmentId, cancellationToken).ConfigureAwait(false) : null;
        var hireDate = request.HireDate.Or(fallback: null) ?? offer.StartDate;
        var employee = await sender.Send(
            new HireEmployeeCommand
            {
                FirstName = new Optional<string?>(protector.Unprotect(application.FirstName)),
                LastName = new Optional<string?>(protector.Unprotect(application.LastName)),
                WorkEmail = new Optional<string?>(request.WorkEmail.Or(fallback: null) ?? (application.Email is { } email ? protector.Unprotect(email) : null)),
                BaseAnnualSalary = new Optional<decimal?>(offer.ProposedSalary),
                HireDate = new Optional<DateOnly?>(hireDate),
                DepartmentId = new Optional<Guid?>(position.DepartmentId),
                BusinessUnitId = new Optional<Guid?>(department?.BusinessUnitId),
                CostCenterId = new Optional<Guid?>(department?.CostCenterId),
                PositionId = new Optional<Guid?>(position.Id),
                JobGradeId = new Optional<Guid?>(position.JobGradeId),
                ManagerId = new Optional<Guid?>(request.ManagerId.Or(fallback: null) ?? department?.ManagerEmployeeId),
                EmploymentType = new Optional<string?>(offer.EmploymentType),
                ContractType = new Optional<string?>(offer.ContractType),
                WeeklyHours = new Optional<decimal?>(offer.WeeklyHours),
                ProbationMonths = new Optional<int?>(offer.ProbationMonths),
            },
            cancellationToken).ConfigureAwait(false);
        var record = await employees.GetByIdAsync(employee.Id, cancellationToken).ConfigureAwait(false);
        if (record is not null)
        {
            record.PersonalEmail = application.Email;
            record.Phone = application.Phone;
            record.Currency = offer.Currency;
            employees.Update(record);
        }

        await stages.EnterAsync(application, ApplicationStages.Hired, note: null, cancellationToken).ConfigureAwait(false);
        application.HiredEmployeeId = employee.Id;
        application.PrivacyConsentExpiresAt = null;
        applications.Update(application);
        opening.HiresCount++;
        if (opening.HiresCount >= opening.OpeningsCount)
        {
            opening.Status = JobOpeningStatuses.ClosedFilled;
            opening.ClosedAt = clock.GetUtcNow().UtcDateTime;
        }

        openings.Update(opening);
        var started = request.StartOnboarding.Or(fallback: null) ?? true
            ? await onboarding.StartAsync(employee.Id, hireDate, cancellationToken).ConfigureAwait(false)
            : new CandidateOnboardingDto { Status = RecruitingOnboarding.NotAvailable };
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CandidateHireDto
        {
            Application = await loader.DetailAsync(application, cancellationToken).ConfigureAwait(false),
            Employee = new CandidateHiredEmployeeDto { Id = employee.Id, EmployeeNumber = employee.EmployeeNumber, FullName = employee.FullName, HireDate = employee.HireDate },
            JobOpening = (await openingLoader.ViewAsync([opening], cancellationToken).ConfigureAwait(false))[0],
            Onboarding = started,
        };
    }
}
