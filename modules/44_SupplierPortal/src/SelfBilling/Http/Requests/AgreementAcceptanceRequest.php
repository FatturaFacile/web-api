<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The evidence that the supplier accepted the self-billing procedure on paper or by mail: the date of the signature, a
 * reference and, optionally, the signed document (multipart).
 */
final class AgreementAcceptanceRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware and the policy.
     */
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
            'signed_on' => ['required', 'date_format:Y-m-d', 'before_or_equal:today'],
            'reference' => ['required', 'string', 'max:100'],
            'document' => ['nullable', 'file', 'mimes:pdf,jpg,jpeg,png', 'max:'.(int) config('supplier_portal.upload_max_kilobytes')],
        ];
    }
}
