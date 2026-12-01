<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Upgrade or downgrade of the seats / GB of a cloud subscription from a day of the current billing period.
 */
final class SeatChangeRequest extends FormRequest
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
            'new_quantity' => ['required', 'numeric', 'min:0', 'max:1000000'],
            'effective_date' => ['required', 'date'],
            'reason' => ['nullable', 'string', 'max:1000'],
            'requires_customer_approval' => ['nullable', 'boolean'],
        ];
    }
}
