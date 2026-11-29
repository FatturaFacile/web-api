<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Ingest the structured payload of a digital photometer or of a dosing controller.
 */
final class IngestPhotometerRequest extends FormRequest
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
        return [
            'installation_id' => ['required', 'uuid', $this->inTenant('pool_installations')],
            'device' => ['required', Rule::in((array) config('pool_wellness.ingestion.devices'))],
            'device_id' => ['nullable', 'string', 'max:80'],
            'payload' => ['required', 'array'],
        ];
    }
}
