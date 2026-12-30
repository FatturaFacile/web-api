using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Tells what an erasure would have to keep.</summary>
/// <param name="Id">The request.</param>
public sealed record PreviewErasureQuery(Guid Id) : IRequest<ErasurePreviewDto>;
