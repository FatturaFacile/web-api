<?php

declare(strict_types=1);

namespace Modules\AccountsPayable\Services;

use Modules\AccountsPayable\Enums\OpenItemStatus;
use Modules\AccountsPayable\Models\ApOpenItem;
use Modules\Procurement\Contracts\InvoiceHoldGatewayInterface;

/**
 * Adapter of the procurement matching on the supplier ledger: a blocked 3-way match blocks the open item of the invoice,
 * a credit note request puts it in dispute, and a resolved or overridden match releases it. A hold of someone else is
 * left alone; the history of the open item records every change with the reason.
 */
final readonly class MatchingHoldGateway implements InvoiceHoldGatewayInterface
{
    public function __construct(private OpenItemService $items) {}

    public function hold(string $tenantId, string $passiveInvoiceId, bool $dispute, string $reason, ?string $actorId): bool
    {
        $item = $this->item($tenantId, $passiveInvoiceId);

        if ($item === null || $item->statusEnum() === OpenItemStatus::Paid || ! $item->hasOpenBalance()) {
            return false;
        }

        $target = $dispute ? OpenItemStatus::Disputed : OpenItemStatus::Blocked;

        if ($item->isHeld()) {
            if (! $this->placedByMatching($item) || $item->statusEnum() === $target) {
                return false;
            }

            $this->items->release($tenantId, (string) $item->id, 'Match status changed', $actorId);
        }

        $this->items->hold($tenantId, (string) $item->id, $target, self::ReasonPrefix.$reason, $actorId);

        return true;
    }

    public function release(string $tenantId, string $passiveInvoiceId, string $reason, ?string $actorId): bool
    {
        $item = $this->item($tenantId, $passiveInvoiceId);

        if ($item === null || ! $item->isHeld() || ! $this->placedByMatching($item)) {
            return false;
        }

        $this->items->release($tenantId, (string) $item->id, self::ReasonPrefix.$reason, $actorId);

        return true;
    }

    private function item(string $tenantId, string $passiveInvoiceId): ?ApOpenItem
    {
        return ApOpenItem::query()->where('tenant_id', $tenantId)->where('passive_invoice_id', $passiveInvoiceId)->first();
    }

    private function placedByMatching(ApOpenItem $item): bool
    {
        return str_starts_with((string) $item->hold_reason, self::ReasonPrefix);
    }
}
