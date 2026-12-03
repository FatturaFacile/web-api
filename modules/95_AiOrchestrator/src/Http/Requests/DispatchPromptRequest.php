<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiOrchestrator\Application\Commands\DispatchUnifiedLlmPromptCommand;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Domain\ValueObjects\AiImage;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;

/**
 * A request to the model of a capability: a prompt (with images for the vision capability) or, for the embedding capability, texts.
 */
final class DispatchPromptRequest extends FormRequest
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
            'prompt' => ['nullable', 'string', 'max:100000'],
            'system' => ['nullable', 'string', 'max:20000'],
            'history' => ['sometimes', 'array', 'max:50'],
            'history.*.role' => ['required', Rule::in(['user', 'assistant'])],
            'history.*.content' => ['required', 'string', 'max:100000'],
            'images' => ['sometimes', 'array', 'max:8'],
            'images.*.mime_type' => ['required', Rule::in(['image/png', 'image/jpeg', 'image/webp', 'image/gif', 'application/pdf'])],
            'images.*.base64' => ['required', 'string', 'max:14000000'],
            'texts' => ['sometimes', 'array', 'max:100'],
            'texts.*' => ['string', 'max:20000'],
            'temperature' => ['nullable', 'numeric', 'min:0', 'max:2'],
            'max_output_tokens' => ['nullable', 'integer', 'min:1', 'max:32000'],
            'entities' => ['sometimes', 'array', 'max:100'],
            'entities.*.type' => ['required', Rule::in(['PERSON', 'COMPANY', 'ADDRESS'])],
            'entities.*.value' => ['required', 'string', 'max:200'],
        ];
    }

    public function toCommand(string $tenantId, ?string $userId): DispatchUnifiedLlmPromptCommand
    {
        $images = [];

        foreach ((array) $this->input('images', []) as $image) {
            $images[] = new AiImage((string) $image['mime_type'], (string) $image['base64']);
        }

        $history = [];

        foreach ((array) $this->input('history', []) as $turn) {
            $history[] = ['role' => (string) $turn['role'], 'content' => (string) $turn['content']];
        }

        $entities = [];

        foreach ((array) $this->input('entities', []) as $entity) {
            $entities[] = ['type' => (string) $entity['type'], 'value' => (string) $entity['value']];
        }

        return new DispatchUnifiedLlmPromptCommand(
            tenantId: $tenantId,
            userId: $userId,
            capability: TaskCapability::from((string) $this->input('task_capability')),
            prompt: new AiPrompt(
                userPrompt: (string) $this->input('prompt', ''),
                system: $this->filled('system') ? (string) $this->input('system') : null,
                history: $history,
                images: $images,
                temperature: $this->filled('temperature') ? (float) $this->input('temperature') : 0.2,
                maxOutputTokens: $this->filled('max_output_tokens') ? (int) $this->input('max_output_tokens') : null,
                entities: $entities,
            ),
            texts: array_values(array_map('strval', (array) $this->input('texts', []))),
        );
    }
}
