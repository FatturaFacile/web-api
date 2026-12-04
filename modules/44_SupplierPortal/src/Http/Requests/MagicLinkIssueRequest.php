<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Models\SupplierMagicLink;

/**
 * A buyer sends a scoped magic link to a supplier.
 */
final class MagicLinkIssueRequest extends FormRequest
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
            'supplier_id' => ['required', 'uuid'],
            'purpose' => ['required', Rule::in(SupplierMagicLink::Purposes)],
            'subject_id' => ['nullable', 'uuid', 'required_unless:purpose,'.SupplierMagicLink::PurposeLogin],
            'email' => ['nullable', 'email', 'max:190'],
        ];
    }
}
