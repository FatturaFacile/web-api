<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\BillsPortfolio\Http\Requests\Concerns\PortfolioRules;

/**
 * Endorsement of a receivable effect to a supplier, with the supplier open items it settles.
 */
final class EndorseEffectRequest extends FormRequest
{
    use PortfolioRules;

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
            'supplier_id' => ['required', 'uuid', $this->inTenant('contacts')],
            'endorsed_at' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:today'],
            'allocations' => ['nullable', 'array', 'max:100'],
            'allocations.*.ap_open_item_id' => ['required', 'uuid', $this->inTenant('ap_open_items')],
            'allocations.*.amount' => ['required', 'numeric', 'gt:0'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
