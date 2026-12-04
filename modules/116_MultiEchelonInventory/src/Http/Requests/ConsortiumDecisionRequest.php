<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\AuthorizesInventoryManagement;

/**
 * A consortium action without a body (generate a run, approve, order, cancel, remove a member): the decision is the call.
 */
final class ConsortiumDecisionRequest extends FormRequest
{
    use AuthorizesInventoryManagement;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [];
    }
}
