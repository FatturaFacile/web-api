<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Availability split and POP eligibility of an order being typed.
 */
final class PreviewTradeOrderRequest extends FormRequest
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
            'lines' => ['required', 'array', 'min:1', 'max:300'],
            'lines.*.variant_id' => ['required_without:lines.*.barcode', 'nullable', 'uuid', $this->inTenant('eyewear_colorway_variants')],
            'lines.*.barcode' => ['required_without:lines.*.variant_id', 'nullable', 'string', 'max:60'],
            'lines.*.quantity' => ['required', 'integer', 'min:1', 'max:10000'],
        ];
    }
}
