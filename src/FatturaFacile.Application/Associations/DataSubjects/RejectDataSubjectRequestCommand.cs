using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Rejects a request with the reason given to the data subject.</summary>
/// <param name="Id">The request.</param>
/// <param name="Outcome">The reason.</param>
public sealed record RejectDataSubjectRequestCommand(Guid Id, string? Outcome) : IRequest<DataSubjectRequestDto>;
