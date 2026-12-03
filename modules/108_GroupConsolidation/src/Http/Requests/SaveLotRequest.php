<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GroupConsolidation\Domain\Enums\LotKind;

/**
 * Create or change an unrealized profit lot (intercompany inventory or fixed asset transfer).
 */
final class SaveLotRequest extends FormRequest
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
        $presence = $this->isMethod('PUT') || $this->isMethod('PATCH') ? 'sometimes' : 'required';

        return [
            'kind' => [$presence, Rule::in(LotKind::values())],
            'seller_node_id' => [$presence, 'uuid'],
            'buyer_node_id' => [$presence, 'uuid', 'different:seller_node_id'],
            'item_reference' => [$presence, 'string', 'max:160'],
            'lot_reference' => ['nullable', 'string', 'max:160'],
            'original_quantity' => ['sometimes', 'numeric', 'min:0'],
            'remaining_quantity' => ['sometimes', 'numeric', 'min:0'],
            'unit_transfer_price' => ['sometimes', 'numeric', 'min:0'],
            'remaining_value' => ['sometimes', 'numeric', 'min:0'],
            'seller_carrying_value' => ['nullable', 'numeric', 'min:0'],
            'seller_margin_pct' => ['sometimes', 'numeric', 'between:-100,100'],
            'useful_life_years' => ['nullable', 'integer', 'between:1,60'],
            'years_elapsed' => ['nullable', 'numeric', 'between:0,60'],
            'buyer_tax_rate_pct' => ['sometimes', 'numeric', 'between:0,100'],
        ];
    }
}
