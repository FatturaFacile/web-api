<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Action without a body (fee calculation, reconciliation, settlement).
 */
final class ActionRequest extends FormRequest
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
        return [];
    }
}
