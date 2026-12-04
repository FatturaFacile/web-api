<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Partner about to be saved (POST): the key fields the duplicate engine compares.
 */
final class DetectDuplicatesRequest extends FormRequest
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
            'company_name' => ['nullable', 'string', 'max:255'],
            'first_name' => ['nullable', 'string', 'max:120'],
            'last_name' => ['nullable', 'string', 'max:120'],
            'vat_number' => ['nullable', 'string', 'max:40'],
            'uid_number' => ['nullable', 'string', 'max:40'],
            'fiscal_code' => ['nullable', 'string', 'max:40'],
            'iban' => ['nullable', 'string', 'max:40'],
            'email' => ['nullable', 'string', 'max:190'],
            'phone' => ['nullable', 'string', 'max:40'],
            'type' => ['nullable', 'string', 'max:30'],
            'country' => ['nullable', 'string', 'size:2'],
            'exclude_partner_id' => ['nullable', 'uuid'],
            'persist' => ['sometimes', 'boolean'],
        ];
    }

    public function after(): array
    {
        return [
            function ($validator): void {
                $keys = ['company_name', 'first_name', 'last_name', 'vat_number', 'uid_number', 'fiscal_code', 'iban', 'email', 'phone'];
                if (collect($keys)->every(fn (string $key): bool => trim((string) $this->input($key)) === '')) {
                    $validator->errors()->add('company_name', __('mdm.errors.detect_needs_a_key'));
                }
            },
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function payload(): array
    {
        return array_filter($this->safe()->only(['company_name', 'first_name', 'last_name', 'vat_number', 'uid_number', 'fiscal_code', 'iban', 'email', 'phone', 'type', 'country']), static fn (mixed $value): bool => $value !== null && $value !== '');
    }
}
