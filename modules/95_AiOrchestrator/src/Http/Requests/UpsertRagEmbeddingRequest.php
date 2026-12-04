<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\AiOrchestrator\Application\Commands\UpsertEntityRagEmbeddingCommand;

/**
 * Indexes a business record for the RAG search; an empty text removes its chunks.
 */
final class UpsertRagEmbeddingRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'source_entity_type' => ['required', 'string', 'max:80'],
            'source_entity_id' => ['required', 'string', 'max:64'],
            'text' => ['present', 'nullable', 'string', 'max:500000'],
            'required_rbac_permission' => ['nullable', 'string', 'max:120'],
            'metadata' => ['sometimes', 'array'],
        ];
    }

    public function toCommand(string $tenantId, ?string $userId): UpsertEntityRagEmbeddingCommand
    {
        return new UpsertEntityRagEmbeddingCommand(
            tenantId: $tenantId,
            userId: $userId,
            sourceEntityType: (string) $this->input('source_entity_type'),
            sourceEntityId: (string) $this->input('source_entity_id'),
            text: (string) $this->input('text', ''),
            requiredRbacPermission: $this->filled('required_rbac_permission') ? (string) $this->input('required_rbac_permission') : null,
            metadata: (array) $this->input('metadata', []),
        );
    }
}
