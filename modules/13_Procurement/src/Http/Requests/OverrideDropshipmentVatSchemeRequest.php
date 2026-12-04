<?php

declare(strict_types=1);

namespace Modules\Procurement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Procurement\Enums\DropshipVatScheme;

/**
 * Manual override of the VAT scheme of a dropshipment, with the reason that goes to the audit ledger.
 */
final class OverrideDropshipmentVatSchemeRequest extends FormRequest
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
        return [
            'vat_scheme' => ['required', 'string', Rule::in(DropshipVatScheme::values())],
            'reason' => ['required', 'string', 'min:5', 'max:500'],
        ];
    }
}
