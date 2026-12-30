namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>What an erasure deleted and what it kept.</summary>
/// <param name="Mode">full or partial.</param>
/// <param name="Erased">The kinds of data erased.</param>
/// <param name="Kept">The records that keep the identity.</param>
public sealed record ErasureReportDto(string Mode, IReadOnlyList<string> Erased, IReadOnlyList<ErasureHoldDto> Kept);
