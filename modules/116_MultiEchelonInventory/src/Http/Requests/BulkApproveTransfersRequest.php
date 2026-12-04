<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;

/**
 * Approves several transfer suggestions at once.
 */
final class BulkApproveTransfersRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('inventory.manage');
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'ids' => ['required', 'array', 'min:1', 'max:200'],
            'ids.*' => ['uuid', 'distinct'],
        ];
    }
}
