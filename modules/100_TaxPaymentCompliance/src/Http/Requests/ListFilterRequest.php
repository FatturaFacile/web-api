<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TaxPaymentCompliance\Domain\Enums\F24Status;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissAuthorityLevel;
use Modules\TaxPaymentCompliance\Domain\Enums\TransmissionChannel;

/** Filters and paging of the list endpoints. */
final class ListFilterRequest extends FormRequest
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
            'status' => ['nullable', Rule::in(F24Status::values())],
            'transmission_channel' => ['nullable', Rule::in(TransmissionChannel::values())],
            'authority_level' => ['nullable', Rule::in(SwissAuthorityLevel::values())],
            'canton_code' => ['nullable', 'string', 'size:2'],
            'tax_year' => ['nullable', 'integer', 'between:2000,2100'],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'per_page' => ['nullable', 'integer', 'between:1,100'],
            'page' => ['nullable', 'integer', 'min:1'],
        ];
    }
}
