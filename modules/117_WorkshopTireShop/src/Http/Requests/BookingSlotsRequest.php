<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Http\Requests\Concerns\WorkshopTireShopRules;

/**
 * Free appointment slots of a day for a kind of bay.
 */
final class BookingSlotsRequest extends FormRequest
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
            'date' => ['required', 'date_format:Y-m-d'],
            'bay_type' => ['required', Rule::enum(BayType::class)],
            'duration_minutes' => ['nullable', 'integer', 'min:5', 'max:720'],
            'vehicle_id' => ['nullable', 'uuid', $this->inTenant('wts_vehicles')],
            'plate' => ['nullable', 'string', 'max:20'],
        ];
    }
}
