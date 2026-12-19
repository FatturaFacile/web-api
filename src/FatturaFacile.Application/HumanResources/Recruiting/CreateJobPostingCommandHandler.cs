// <copyright file="CreateJobPostingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="CreateJobPostingCommand"/>.</summary>
/// <param name="postings">The postings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateJobPostingCommandHandler(IRepository<JobPosting> postings, IUnitOfWork unitOfWork) : IRequestHandler<CreateJobPostingCommand, JobPostingDto>
{
    /// <inheritdoc/>
    public Task<JobPostingDto> Handle(CreateJobPostingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobPostingDto> HandleCoreAsync(CreateJobPostingCommand request, CancellationToken cancellationToken)
    {
        var posting = new JobPosting
        {
            Title = request.Title.Value!.Trim(),
            Description = request.Description.Or(fallback: null),
            DepartmentId = request.DepartmentId.Or(fallback: null),
            PositionId = request.PositionId.Or(fallback: null),
            Location = request.Location.Or(fallback: null),
            OpensOn = request.OpensOn.Or(fallback: null),
            ClosesOn = request.ClosesOn.Or(fallback: null),
        };
        if (request.EmploymentType.Or(fallback: null) is { } type)
        {
            posting.EmploymentType = type.Trim();
        }

        if (request.Status.Or(fallback: null) is { } status)
        {
            posting.Status = status;
        }

        await postings.AddAsync(posting, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RecruitingViews.PostingOf(posting);
    }
}
