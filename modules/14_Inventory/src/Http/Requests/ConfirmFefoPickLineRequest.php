<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Inventory\Enums\OverrideReasonCode;
use Modules\Inventory\Enums\ShelfLifeSalesChannel;
use Modules\Inventory\Http\Requests\Concerns\ValidatesTenantRecords;

final class ConfirmFefoPickLineRequest extends FormRequest
{
    use ValidatesTenantRecords;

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
            'quantity' => ['required', 'numeric', 'min:0'],
            'destination_bin_id' => ['nullable', 'uuid', $this->tenantExists('warehouse_bins')],
            'sales_channel' => ['nullable', Rule::enum(ShelfLifeSalesChannel::class)],
            'override' => ['nullable', 'array'],
            'override.reason_code' => ['required_with:override', Rule::enum(OverrideReasonCode::class)],
            'override.justification_notes' => ['required_with:override', 'string', 'min:5', 'max:2000'],
            'override.authorizer_id' => ['nullable', 'uuid'],
            'override.authorizer_password' => ['nullable', 'string', 'max:255', 'required_with:override.authorizer_id'],
        ];
    }
}
