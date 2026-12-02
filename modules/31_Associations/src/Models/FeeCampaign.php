<?php

declare(strict_types=1);

namespace Modules\Associations\Models;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Associations\Enums\FeeCampaignStatus;
use Modules\Associations\Enums\FeeChannel;

/**
 * The yearly membership fee run: one item per member, billed in a single batch.
 *
 * @property string $id
 * @property int $fiscal_year
 * @property string $campaign_name
 * @property FeeCampaignStatus $status
 * @property FeeChannel $payment_channel
 * @property string $jurisdiction
 * @property bool $include_open_amount_donation_slip
 * @property ?list<string> $membership_type_ids
 * @property CarbonImmutable $billing_date
 * @property CarbonImmutable $due_date
 * @property int $members_count
 * @property int $processed_count
 * @property string $total_billed_amount
 * @property string $total_collected_amount
 */
final class FeeCampaign extends AssociationRecord
{
    protected $table = 'assoc_fee_campaigns';

    protected function casts(): array
    {
        return [
            'status' => FeeCampaignStatus::class,
            'payment_channel' => FeeChannel::class,
            'billing_date' => 'date',
            'due_date' => 'date',
            'include_open_amount_donation_slip' => 'boolean',
            'membership_type_ids' => 'array',
            'total_billed_amount' => 'decimal:2',
            'total_collected_amount' => 'decimal:2',
            'started_at' => 'datetime',
            'finished_at' => 'datetime',
        ];
    }

    public function items(): HasMany
    {
        return $this->hasMany(FeeCampaignItem::class, 'campaign_id');
    }
}
