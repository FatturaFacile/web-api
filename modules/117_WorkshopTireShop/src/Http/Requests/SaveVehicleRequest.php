<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;
use Modules\WorkshopTireShop\Http\Requests\Concerns\WorkshopTireShopRules;

/**
 * Create a vehicle of the registry or change one (a change sends only the fields it changes).
 */
final class SaveVehicleRequest extends FormRequest
{
    use WorkshopTireShopRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'customer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'license_plate' => [$required, 'string', 'max:20'],
            'vin_number' => ['nullable', 'string', 'size:17'],
            'swiss_type_approval_code' => ['nullable', 'string', 'max:40'],
            'country_code' => ['nullable', Rule::enum(CountryCode::class)],
            'vehicle_class' => ['nullable', Rule::enum(VehicleClass::class)],
            'make' => ['nullable', 'string', 'max:80'],
            'model' => ['nullable', 'string', 'max:120'],
            'version' => ['nullable', 'string', 'max:160'],
            'engine_code' => ['nullable', 'string', 'max:40'],
            'fuel_type' => ['nullable', 'string', 'max:20'],
            'kw_power' => ['nullable', 'integer', 'min:0', 'max:2000'],
            'first_registration_date' => ['nullable', 'date', 'before_or_equal:today'],
            'current_mileage_km' => ['nullable', 'integer', 'min:0', 'max:5000000'],
            'next_inspection_due_date' => ['nullable', 'date'],
            'approved_tire_sizes' => ['nullable', 'array', 'max:20'],
            'approved_tire_sizes.*' => ['string', 'max:30'],
            'digital_service_book_notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
