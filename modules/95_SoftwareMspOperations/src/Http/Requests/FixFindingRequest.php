<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Quick fix of a reconciliation finding.
 */
final class FixFindingRequest extends FormRequest
{
    use MspRules;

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
            'action' => ['required', Rule::in(['add_seats', 'create_subscription', 'dismiss'])],
            'unit_price' => ['nullable', 'numeric', 'gt:0', 'max:10000000'],
        ];
    }
}
