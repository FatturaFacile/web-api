<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Change the stock, price, ETA or images of a variant.
 */
final class UpdateVariantRequest extends FormRequest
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
            'stock_on_hand' => ['sometimes', 'integer', 'min:0', 'max:1000000'],
            'outlet_stock' => ['sometimes', 'integer', 'min:0', 'max:1000000'],
            'unit_price' => ['sometimes', 'numeric', 'min:0', 'max:100000'],
            'next_lot_eta' => ['sometimes', 'nullable', 'date'],
            'front_image_url' => ['sometimes', 'nullable', 'url', 'max:500'],
            'three_quarter_image_url' => ['sometimes', 'nullable', 'url', 'max:500'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
