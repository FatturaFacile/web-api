<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use App\Services\Tenancy\TenantContext;
use Modules\CollectionRemittances\Domain\Enums\RiskStatus;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Models\CustomerCollectionRating;

/**
 * Collection reliability of the customers: every unpaid caused by the customer lowers the score (10 points, 20 from the third unpaid), raises the counter and moves the risk status: from 70 down MEDIUM, below 50 HIGH, below 30 or from 3 unpaids BLOCKED.
 */
final class CreditRatingService
{
    public const int PENALTY = 10;

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function of(string $customerId): CustomerCollectionRating
    {
        return CustomerCollectionRating::query()->firstOrCreate(
            ['customer_id' => $customerId],
            ['tenant_id' => (string) $this->tenantContext->getTenantId(), 'company_id' => (string) $this->tenantContext->getTenantId(), 'score' => 100, 'unpaid_count' => 0, 'unpaid_total_amount' => '0.00', 'risk_status' => RiskStatus::LOW->value],
        );
    }

    /**
     * Records an unpaid. A return that is not the customer's fault (a technical error of the file, a missing mandate information) counts in the figures
     * but does not lower the score.
     */
    public function recordUnpaid(string $customerId, string $amount, bool $customerFault, string $date): CustomerCollectionRating
    {
        $rating = $this->of($customerId);
        $count = $rating->unpaid_count + 1;
        $score = $rating->score;

        if ($customerFault) {
            $score = max(0, $score - ($count >= 3 ? 2 * self::PENALTY : self::PENALTY));
        }

        $rating->fill([
            'unpaid_count' => $count,
            'unpaid_total_amount' => Calc::add((string) $rating->unpaid_total_amount, $amount),
            'score' => $score,
            'risk_status' => $this->statusFor($score, $count)->value,
            'last_unpaid_at' => $date.' 00:00:00',
        ])->save();

        return $rating->refresh();
    }

    public function statusFor(int $score, int $unpaidCount): RiskStatus
    {
        return match (true) {
            $score < 30 || $unpaidCount >= 3 => RiskStatus::BLOCKED,
            $score < 50 => RiskStatus::HIGH,
            $score < 70 => RiskStatus::MEDIUM,
            default => RiskStatus::LOW,
        };
    }
}
