<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\AuthorizesInventoryManagement;

/**
 * Approves the suggested purchase quantities of some calculations: one purchase requisition draft is created for them.
 */
final class CreatePurchaseDraftsRequest extends FormRequest
{
    use AuthorizesInventoryManagement;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'calculation_ids' => ['required', 'array', 'min:1', 'max:200'],
            'calculation_ids.*' => ['required', 'uuid', 'distinct'],
        ];
    }
}
