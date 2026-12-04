<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialEam\Domain\Enums\WorkOrderPriority;

/**
 * Breakdown reported at the line: the scanned QR tag or the selected asset, and what happened.
 */
final class ReportBreakdownRequest extends FormRequest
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
            'asset_tag_qr' => ['required_without:asset_id', 'nullable', 'string', 'max:120'],
            'asset_id' => ['required_without:asset_tag_qr', 'nullable', 'uuid'],
            'failure_description' => ['required', 'string', 'max:5000'],
            'failure_code_iso14224' => ['nullable', 'string', 'max:40'],
            'priority' => ['nullable', Rule::in(WorkOrderPriority::values())],
            'assigned_technician_id' => ['nullable', 'uuid'],
            'external_vendor_id' => ['nullable', 'uuid'],
        ];
    }
}
