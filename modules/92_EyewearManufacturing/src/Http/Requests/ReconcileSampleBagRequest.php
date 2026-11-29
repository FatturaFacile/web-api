<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EyewearManufacturing\Domain\Enums\BagItemStatus;
use Modules\EyewearManufacturing\Domain\Enums\MissingResolution;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Reconcile the returns, sales and missing frames of a sample bag.
 */
final class ReconcileSampleBagRequest extends FormRequest
{
    use EyewearRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'resolutions' => ['nullable', 'array', 'max:1000'],
            'resolutions.*.barcode' => ['required', 'string', 'max:60'],
            'resolutions.*.status' => ['required', Rule::in(array_values(array_diff(BagItemStatus::values(), [BagItemStatus::IN_CONSIGNMENT->value])))],
            'close' => ['nullable', 'boolean'],
            'outlet_warehouse_id' => ['nullable', 'uuid', $this->inTenant('warehouses')],
            'missing_resolution' => ['nullable', Rule::in(MissingResolution::values())],
            'customer_contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'jurisdiction' => ['nullable', Rule::in(['IT', 'CH'])],
        ];
    }
}
