<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiOrchestrator\Application\Queries\TestAiProviderConnectivityQuery;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;

/**
 * Handshake with the provider of a capability, with the values of the form that may not be saved yet.
 */
final class TestConnectivityRequest extends FormRequest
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
            'task_capability' => ['required', Rule::in(TaskCapability::values())],
            'target' => ['sometimes', Rule::in(['primary', 'fallback'])],
            'provider' => ['nullable', Rule::in(AiProvider::values())],
            'model' => ['nullable', 'string', 'max:160'],
            'endpoint_base_url' => ['nullable', 'string', 'max:500'],
            'api_key' => ['nullable', 'string', 'max:500'],
        ];
    }

    public function toQuery(string $tenantId): TestAiProviderConnectivityQuery
    {
        return new TestAiProviderConnectivityQuery(
            tenantId: $tenantId,
            capability: TaskCapability::from((string) $this->input('task_capability')),
            target: (string) $this->input('target', 'primary'),
            provider: $this->filled('provider') ? AiProvider::from((string) $this->input('provider')) : null,
            model: $this->filled('model') ? (string) $this->input('model') : null,
            endpointBaseUrl: $this->filled('endpoint_base_url') ? (string) $this->input('endpoint_base_url') : null,
            apiKey: $this->filled('api_key') ? (string) $this->input('api_key') : null,
        );
    }
}
