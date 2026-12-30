namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>What the law obliges to keep if a request is completed with an erasure.</summary>
/// <param name="Kept">The records that keep the identity.</param>
public sealed record ErasurePreviewDto(IReadOnlyList<ErasureHoldDto> Kept);
