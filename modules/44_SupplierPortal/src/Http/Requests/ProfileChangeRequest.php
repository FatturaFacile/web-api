<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Request to change the company data a supplier holds with the buyer (bank details have their own request).
 */
final class ProfileChangeRequest extends FormRequest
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
            'company_name' => ['nullable', 'string', 'max:190'],
            'email' => ['nullable', 'email', 'max:190'],
            'phone' => ['nullable', 'string', 'max:40'],
            'pec' => ['nullable', 'email', 'max:190'],
            'sdi_code' => ['nullable', 'string', 'max:7'],
            'reason' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
