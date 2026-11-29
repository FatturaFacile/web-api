<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Pattern execution: where the new reusable remnants are stored.
 */
final class ConfirmPatternRequest extends FormRequest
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
        return ['location' => ['nullable', 'string', 'max:80'], 'warehouse_id' => ['nullable', 'uuid']];
    }
}
