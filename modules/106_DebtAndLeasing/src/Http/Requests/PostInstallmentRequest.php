<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Post an installment to the Prima Nota and/or book the yearly maxicanone deferral of a lease.
 */
final class PostInstallmentRequest extends FormRequest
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
            'installment_number' => ['nullable', 'integer', 'min:1', 'max:1000'],
            'posting_date' => ['nullable', 'date_format:Y-m-d'],
            'post_installment' => ['nullable', 'boolean'],
            'post_maxicanone_deferral' => ['nullable', 'boolean'],
            'fiscal_year' => ['nullable', 'integer', 'min:2000', 'max:2200'],
        ];
    }
}
