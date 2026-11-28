<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ElectronicsRepair\Domain\Enums\RmaStatus;

/**
 * Move a supplier RMA claim forward.
 */
final class UpdateClaimRequest extends FormRequest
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
            'status' => ['required', Rule::in(RmaStatus::values())],
            'tracking_code' => ['nullable', 'string', 'max:80'],
            'credit_note_reference' => ['nullable', 'string', 'max:80'],
            'credit_amount' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
        ];
    }
}
