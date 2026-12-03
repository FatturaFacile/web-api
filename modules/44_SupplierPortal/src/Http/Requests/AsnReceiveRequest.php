<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The warehouse receives an advance shipping notice: date, warehouse and whether the goods wait for inspection.
 */
final class AsnReceiveRequest extends FormRequest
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
            'received_date' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:today'],
            'warehouse_id' => ['nullable', 'uuid'],
            'inspection_required' => ['nullable', 'boolean'],
        ];
    }
}
