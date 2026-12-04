<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Associations\Enums\FeeChannel;

final class StoreFeeCampaignRequest extends PreviewFeeCampaignRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            ...parent::rules(),
            'campaign_name' => ['required', 'string', 'max:255'],
            'billing_date' => ['required', 'date'],
            'due_date' => ['required', 'date', 'after_or_equal:billing_date'],
            'payment_channel' => ['sometimes', 'nullable', Rule::enum(FeeChannel::class)],
            'include_open_amount_donation_slip' => ['sometimes', 'boolean'],
        ];
    }
}
