<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\SolarOm\Domain\Enums\CampaignType;
use Modules\SolarOm\Domain\Enums\CleaningMethod;

/**
 * Schedules a washing or mowing campaign, or confirms a proposal into the calendar (`campaign_type` is then not needed).
 */
final class ScheduleCampaignRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'campaign_type' => [$this->route('campaignId') === null ? 'required' : 'sometimes', Rule::enum(CampaignType::class)],
            'cleaning_method' => ['nullable', Rule::enum(CleaningMethod::class)],
            'scheduled_date' => ['required', 'date'],
            'cost' => ['nullable', 'numeric', 'min:0', 'max:99999999'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
