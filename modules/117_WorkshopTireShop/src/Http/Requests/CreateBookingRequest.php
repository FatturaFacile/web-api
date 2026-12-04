<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Http\Requests\Concerns\WorkshopTireShopRules;

/**
 * Book a bay slot (customer facing booking widget): the vehicle by id or by plate (with the token of the reminder link), the kind of bay and the start.
 */
final class CreateBookingRequest extends FormRequest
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
        return [
            'vehicle_id' => ['nullable', 'uuid', 'required_without:plate', $this->inTenant('wts_vehicles')],
            'plate' => ['nullable', 'string', 'max:20', 'required_without:vehicle_id'],
            'link_token' => ['nullable', 'string', 'max:200'],
            'bay_type' => ['required', Rule::enum(BayType::class)],
            'start' => ['required', 'date', 'after:now'],
            'duration_minutes' => ['nullable', 'integer', 'min:5', 'max:720'],
            'bay_id' => ['nullable', 'uuid', $this->inTenant('workshop_bays', false)],
            'courtesy_car_vehicle_id' => ['nullable', 'uuid', $this->inTenant('wts_vehicles')],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
