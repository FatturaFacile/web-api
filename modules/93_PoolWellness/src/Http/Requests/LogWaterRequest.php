<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Domain\Enums\ReadingSource;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Evaluate and store a water sample of an installation (the pool is required here).
 */
final class LogWaterRequest extends FormRequest
{
    use PoolRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return array_merge($this->evaluationRules(), [
            'installation_id' => ['required', 'uuid', $this->inTenant('pool_installations')],
            'visit_id' => ['nullable', 'uuid', $this->inTenant('pool_service_visits')],
            'logged_at' => ['nullable', 'date'],
            'source' => ['required', Rule::enum(ReadingSource::class)],
            'device_id' => ['nullable', 'string', 'max:80'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ]);
    }
}
