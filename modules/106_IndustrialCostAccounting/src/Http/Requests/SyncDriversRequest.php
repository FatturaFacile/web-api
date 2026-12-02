<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Pull the ERP driver volumes of a period.
 */
final class SyncDriversRequest extends FormRequest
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
            'period_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'period_month' => ['required', 'integer', 'min:1', 'max:12'],
        ];
    }
}
