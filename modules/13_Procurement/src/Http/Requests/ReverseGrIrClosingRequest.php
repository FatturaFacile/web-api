<?php

declare(strict_types=1);

namespace Modules\Procurement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Manual reversal of a GR/IR accrual: optional reason and reversal date (default: first day of the next period).
 */
final class ReverseGrIrClosingRequest extends FormRequest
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
            'reason' => ['nullable', 'string', 'max:500'],
            'reversal_date' => ['nullable', 'date'],
        ];
    }
}
