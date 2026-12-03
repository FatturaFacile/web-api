<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Options of a consolidation run.
 */
final class ExecuteConsolidationRequest extends FormRequest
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
            'finalize' => ['sometimes', 'boolean'],
            'translate_only' => ['sometimes', 'boolean'],
            'force' => ['sometimes', 'boolean'],
        ];
    }
}
