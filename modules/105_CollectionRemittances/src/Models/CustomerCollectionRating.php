<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\CollectionRemittances\Domain\Enums\RiskStatus;

/**
 * Collection reliability of a customer: a score from 0 to 100 that falls with every unpaid, the unpaid counter and the risk status.
 *
 * @property string $customer_id
 * @property int $score
 * @property int $unpaid_count
 * @property string $unpaid_total_amount
 * @property RiskStatus $risk_status
 * @property CarbonInterface|null $last_unpaid_at
 */
final class CustomerCollectionRating extends BaseEnterpriseModel
{
    protected $table = 'customer_collection_ratings';

    protected function casts(): array
    {
        return [
            'score' => 'integer',
            'unpaid_count' => 'integer',
            'unpaid_total_amount' => 'decimal:2',
            'risk_status' => RiskStatus::class,
            'last_unpaid_at' => 'datetime',
        ];
    }
}
