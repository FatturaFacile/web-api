<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\CampaignChannel;

/**
 * Campaign settings of the company: enabled flag, reminder windows, season switch dates, channels and template codes.
 */
final class SaveCampaignSettingsRequest extends FormRequest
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
            'enabled' => ['sometimes', 'boolean'],
            'inspection_windows' => ['sometimes', 'array', 'min:1', 'max:6'],
            'inspection_windows.*' => ['integer', 'min:0', 'max:365'],
            'season_windows' => ['sometimes', 'array', 'min:1', 'max:6'],
            'season_windows.*' => ['integer', 'min:0', 'max:365'],
            'season_switch' => ['sometimes', 'array'],
            'season_switch.summer_from' => ['required_with:season_switch', 'string', 'regex:/^(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])$/'],
            'season_switch.winter_from' => ['required_with:season_switch', 'string', 'regex:/^(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])$/'],
            'channels' => ['sometimes', 'array', 'min:1', 'max:3'],
            'channels.*' => ['distinct', Rule::enum(CampaignChannel::class)],
            'template_codes' => ['sometimes', 'array'],
            'template_codes.inspection' => ['nullable', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/'],
            'template_codes.season' => ['nullable', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/'],
            'booking_base_url' => ['nullable', 'url', 'max:255'],
        ];
    }
}
