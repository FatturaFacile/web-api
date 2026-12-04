<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\Enums\VatRegime;

/**
 * Create or change a storage tariff of the tire hotel.
 */
final class SaveStorageTariffRequest extends FormRequest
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
        $create = $this->isMethod('POST');
        $required = $create ? 'required' : 'sometimes';

        return [
            'code' => [$create ? 'required' : 'prohibited', 'string', 'max:40', 'regex:/^[A-Za-z0-9_-]+$/'],
            'season' => [$required, Rule::enum(SeasonType::class)],
            'fee_amount' => [$required, 'numeric', 'min:0', 'max:100000'],
            'currency' => [$required, Rule::in(['CHF', 'EUR'])],
            'per_months' => [$required, 'integer', 'min:1', 'max:36'],
            'vat_rate_key' => ['nullable', Rule::enum(VatRegime::class)],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
