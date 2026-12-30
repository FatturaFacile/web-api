using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Handles <see cref="CompleteDataSubjectRequestCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="requests">The requests.</param>
/// <param name="members">The people.</param>
/// <param name="erasure">The erasure.</param>
/// <param name="files">The private file store.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CompleteDataSubjectRequestCommandHandler(
    AssociationCapabilityGate gate,
    DataSubjectRequests requests,
    IRepository<AssociationMember> members,
    MemberErasureService erasure,
    IAssociationFileStore files,
    ICurrentUserService currentUser,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CompleteDataSubjectRequestCommand, DataSubjectRequestDto>
{
    private static readonly string[] MemberKinds = ["erasure", "restriction", "access", "portability"];

    /// <inheritdoc/>
    public Task<DataSubjectRequestDto> Handle(CompleteDataSubjectRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataSubjectRequestDto> HandleCoreAsync(CompleteDataSubjectRequestCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var entry = await requests.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var member = entry.MemberId is { } memberId
            ? await members.GetByIdAsync(memberId, cancellationToken).ConfigureAwait(false)
            : null;
        if (member is null && MemberKinds.Contains(entry.Kind, StringComparer.Ordinal))
        {
            throw AssociationErrors.RuleViolation("association_privacy.request_needs_member", "This request can only be completed for a person of the registry.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        IReadOnlyList<string> erasedFiles = [];
        if (entry.Kind == AssociationDataSubjectRequest.ErasureKind)
        {
            var result = await erasure.EraseAsync(member!, now, cancellationToken).ConfigureAwait(false);
            entry.ErasureReport = JsonSerializer.Serialize(result.Report);
            erasedFiles = result.Files;
        }
        else if (entry.Kind == AssociationDataSubjectRequest.RestrictionKind)
        {
            member!.ProcessingRestrictedAt = now;
        }

        entry.Status = AssociationDataSubjectRequest.CompletedStatus;
        entry.OutcomeProtected = protector.Protect(request.Outcome!);
        entry.HandledBy = currentUser.UserId;
        entry.CompletedAt = now;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // The files go only after the database no longer refers to them.
        foreach (var path in erasedFiles.Where(p => p.Length > 0))
        {
            await files.DeleteAsync(path, cancellationToken).ConfigureAwait(false);
        }

        return requests.Present(entry);
    }
}
