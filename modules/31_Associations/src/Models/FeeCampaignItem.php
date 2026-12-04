<?php

declare(strict_types=1);

namespace Modules\Associations\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Associations\Enums\FeeCampaignItemStatus;
use Modules\Associations\Enums\FeeChannel;

/**
 * The fee of one member in a campaign, with the discount applied and the assignment that carries its instalments.
 *
 * @property string $id
 * @property string $campaign_id
 * @property string $member_id
 * @property ?string $fee_assignment_id
 * @property string $base_amount
 * @property string $discount_amount
 * @property string $final_amount
 * @property FeeCampaignItemStatus $status
 * @property FeeChannel $payment_channel
 * @property ?string $payment_reference
 * @property ?string $waive_reason
 * @property ?string $failure_reason
 * @property-read Member $member
 * @property-read ?FeeAssignment $assignment
 */
final class FeeCampaignItem extends AssociationRecord
{
    protected $table = 'assoc_fee_campaign_items';

    protected function casts(): array
    {
        return [
            'status' => FeeCampaignItemStatus::class,
            'payment_channel' => FeeChannel::class,
            'base_amount' => 'decimal:2',
            'discount_amount' => 'decimal:2',
            'final_amount' => 'decimal:2',
        ];
    }

    public function member(): BelongsTo
    {
        return $this->belongsTo(Member::class, 'member_id');
    }

    public function campaign(): BelongsTo
    {
        return $this->belongsTo(FeeCampaign::class, 'campaign_id');
    }

    public function assignment(): BelongsTo
    {
        return $this->belongsTo(FeeAssignment::class, 'fee_assignment_id');
    }
}
