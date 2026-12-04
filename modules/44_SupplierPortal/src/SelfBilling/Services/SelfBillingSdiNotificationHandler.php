<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use App\Contracts\Sdi\SdiNotificationHandler;
use Modules\SupplierPortal\SelfBilling\Enums\FiscalRegime;
use Modules\SupplierPortal\SelfBilling\Enums\RunStatus;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;

/**
 * Feeds the SDI receipts of an issued self-billed document into the run: delivered (RC, DT), not delivered (MC, AT,
 * the document is valid and waits in the tax drawer of the supplier), accepted (NEC1) and rejected (NS, NEC2). A receipt
 * only moves the run forward; the final outcomes (accepted, rejected) are never overwritten by a late one.
 */
final readonly class SelfBillingSdiNotificationHandler implements SdiNotificationHandler
{
    /** @var array<string, string> */
    private const array OUTCOME_BY_EVENT = [
        'RC' => SelfBillingRun::SdiDelivered,
        'DT' => SelfBillingRun::SdiDelivered,
        'MC' => SelfBillingRun::SdiUndelivered,
        'AT' => SelfBillingRun::SdiUndelivered,
        'NEC1' => SelfBillingRun::SdiAccepted,
        'NS' => SelfBillingRun::SdiRejected,
        'NEC2' => SelfBillingRun::SdiRejected,
    ];

    /** @var array<string, int> */
    private const array RANK = [
        SelfBillingRun::SdiSent => 1,
        SelfBillingRun::SdiUndelivered => 2,
        SelfBillingRun::SdiDelivered => 3,
        SelfBillingRun::SdiAccepted => 4,
        SelfBillingRun::SdiRejected => 4,
    ];

    public function __construct(private SelfBillingRunService $runs) {}

    public function tenantIdFor(string $uuid): ?string
    {
        return $this->runOf($uuid)?->tenant_id;
    }

    public function apply(string $uuid, string $eventType, ?string $message): bool
    {
        $outcome = self::OUTCOME_BY_EVENT[$eventType] ?? null;
        $run = $this->runOf($uuid);

        if ($outcome === null || $run === null) {
            return false;
        }

        if ($run->statusEnum() !== RunStatus::Issued || $run->fiscal_regime !== FiscalRegime::It->value) {
            return false;
        }

        $current = (string) $run->sdi_status;

        if (in_array($current, [SelfBillingRun::SdiAccepted, SelfBillingRun::SdiRejected], true)
            || (self::RANK[$current] ?? 0) >= self::RANK[$outcome]) {
            return false;
        }

        $this->runs->recordSdiOutcome($run, $outcome, $message, null);

        return true;
    }

    private function runOf(string $uuid): ?SelfBillingRun
    {
        return SelfBillingRun::withoutGlobalScopes()->where('sdi_identifier', $uuid)->latest('sdi_sent_at')->first();
    }
}
