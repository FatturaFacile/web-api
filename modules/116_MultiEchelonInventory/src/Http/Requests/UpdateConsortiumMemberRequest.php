<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\AuthorizesInventoryManagement;

/**
 * Sets the fixed share of a consortium member.
 */
final class UpdateConsortiumMemberRequest extends FormRequest
{
    use AuthorizesInventoryManagement;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['share_pct' => ['present', 'nullable', 'numeric', 'min:0', 'max:100']];
    }
}
