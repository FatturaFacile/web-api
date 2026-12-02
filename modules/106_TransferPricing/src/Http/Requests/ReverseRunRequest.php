<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Reversal of an allocation run: the reason is mandatory for the audit trail.
 */
final class ReverseRunRequest extends FormRequest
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
            'reason' => ['required', 'string', 'min:3', 'max:1000'],
        ];
    }
}
