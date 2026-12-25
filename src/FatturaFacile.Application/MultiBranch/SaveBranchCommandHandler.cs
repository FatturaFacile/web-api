// <copyright file="SaveBranchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="SaveBranchCommand"/>.</summary>
/// <param name="records">The branches the user may work on.</param>
/// <param name="branches">The branches.</param>
/// <param name="references">The reference checks.</param>
/// <param name="jurisdiction">The jurisdiction of the tenant.</param>
/// <param name="views">The branch views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveBranchCommandHandler(
    BranchRecords records,
    IRepository<Branch> branches,
    BranchReferences references,
    MultiBranchJurisdiction jurisdiction,
    BranchViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveBranchCommand, CompanyBranchDto>
{
    /// <inheritdoc/>
    public Task<CompanyBranchDto> Handle(SaveBranchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Ensure(Branch branch, bool swiss)
    {
        IBranchCompliance compliance = swiss ? new SwissBranchCompliance() : new ItalianBranchCompliance();
        if (compliance.Validate(branch) is { } issue)
        {
            throw MultiBranchErrors.Compliance(issue);
        }

        if (swiss && branch.SeparateVatActivityArt36Id is not null)
        {
            throw MultiBranchErrors.Compliance(new BranchIssue("separate_vat_activity_art36_id", "art36_not_applicable_ch", "Separate activities under Art. 36 DPR 633/72 apply to Italian companies only."));
        }
    }

    private async Task<CompanyBranchDto> HandleCoreAsync(SaveBranchCommand request, CancellationToken cancellationToken)
    {
        var existing = request.Id is { } id ? await records.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        await references.EnsureAsync(request, cancellationToken).ConfigureAwait(false);
        var swiss = await jurisdiction.IsSwissAsync(cancellationToken).ConfigureAwait(false);
        var branch = existing ?? new Branch(request.BranchCode.Value!, request.Name.Value!, BranchTypeCodes.FromCode(request.BranchType.Value!))
        {
            AddressCountry = swiss ? "CH" : "IT",
            IsHeadquarters = false,
        };
        BranchChanges.Apply(request, branch);
        Ensure(branch, swiss);

        if (request.IsHeadquarters.Value == true)
        {
            var own = branch.Id;
            foreach (var other in await branches.ListAsync(b => b.IsHeadquarters && b.Id != own, cancellationToken).ConfigureAwait(false))
            {
                other.SetHeadquarters(isHeadquarters: false);
                branches.Update(other);
            }
        }

        if (existing is null)
        {
            await branches.AddAsync(branch, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            branches.Update(branch);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(branch, cancellationToken).ConfigureAwait(false);
    }
}
