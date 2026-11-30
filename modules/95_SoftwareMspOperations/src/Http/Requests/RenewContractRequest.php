<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Renewal of a contract: the new term and pack; the rules of the old contract are inherited.
 */
final class RenewContractRequest extends FormRequest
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
            'starts_on' => ['required', 'date'],
            'ends_on' => ['nullable', 'date', 'after_or_equal:starts_on'],
            'purchased_hours' => ['required', 'numeric', 'min:0', 'max:100000'],
            'name' => ['nullable', 'string', 'max:200'],
            'monthly_fee' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
            'hourly_rate' => ['nullable', 'numeric', 'min:0', 'max:100000'],
        ];
    }
}
