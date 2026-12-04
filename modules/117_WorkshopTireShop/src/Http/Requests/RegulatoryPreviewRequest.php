<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;

/**
 * Live preview of the regulatory data of a vehicle form: next inspection date and rule of a country, class and first registration, and the parsing of
 * the type approval code.
 */
final class RegulatoryPreviewRequest extends FormRequest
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
            'country_code' => ['required', Rule::enum(CountryCode::class)],
            'vehicle_class' => ['nullable', Rule::enum(VehicleClass::class)],
            'first_registration_date' => ['nullable', 'date_format:Y-m-d'],
            'type_approval' => ['nullable', 'string', 'max:60'],
        ];
    }
}
