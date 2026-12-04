<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\AuthorizesInventoryManagement;

/**
 * Invites a company to a consortium by its company id, with the fixed share it would carry under the fixed-share allocation.
 */
final class InviteConsortiumMemberRequest extends FormRequest
{
    use AuthorizesInventoryManagement;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'member_tenant_id' => ['required', 'uuid'],
            'share_pct' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
