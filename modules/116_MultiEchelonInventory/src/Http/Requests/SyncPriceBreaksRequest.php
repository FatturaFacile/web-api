<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\AuthorizesInventoryManagement;

/**
 * Replaces the supplier price breaks of a consortium agreement.
 */
final class SyncPriceBreaksRequest extends FormRequest
{
    use AuthorizesInventoryManagement;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'breaks' => ['present', 'array', 'max:100'],
            'breaks.*.item_sku' => ['nullable', 'string', 'max:80'],
            'breaks.*.min_quantity' => ['required', 'numeric', 'gt:0', 'max:99999999'],
            'breaks.*.unit_price' => ['required', 'numeric', 'min:0', 'max:99999999'],
        ];
    }
}
