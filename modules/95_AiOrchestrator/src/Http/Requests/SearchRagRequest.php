<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Requests;

use App\Models\User;
use Illuminate\Foundation\Http\FormRequest;
use Modules\AiOrchestrator\Application\Queries\SearchRagKnowledgeQuery;

/**
 * Similarity search over the indexed records; the result is limited to what the signed-in user may read.
 */
final class SearchRagRequest extends FormRequest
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
            'query' => ['required', 'string', 'max:20000'],
            'entity_types' => ['sometimes', 'array', 'max:20'],
            'entity_types.*' => ['string', 'max:80'],
            'limit' => ['nullable', 'integer', 'min:1', 'max:50'],
        ];
    }

    public function toQuery(string $tenantId): SearchRagKnowledgeQuery
    {
        $user = $this->user();

        return new SearchRagKnowledgeQuery(
            tenantId: $tenantId,
            user: $user instanceof User ? $user : null,
            queryText: (string) $this->input('query'),
            entityTypes: $this->has('entity_types') ? array_values(array_map('strval', (array) $this->input('entity_types'))) : null,
            limit: $this->filled('limit') ? (int) $this->input('limit') : (int) config('ai_orchestrator.rag.default_limit', 8),
        );
    }
}
