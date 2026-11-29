<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Queries;

use Modules\PoolWellness\Domain\Enums\BillingStatus;
use Modules\PoolWellness\Http\Resources\ContactName;
use Modules\PoolWellness\Models\ServiceVisitConsumable;

/**
 * Consumables used outside the contracts, staged for the periodic invoice and grouped by customer and electronic invoicing channel
 * (FatturaPA for Italian customers, Swiss QR-Bill for Swiss ones).
 */
final class BillingQueries
{
    /**
     * @return list<array<string, mixed>>
     */
    public function pendingLines(): array
    {
        $lines = ServiceVisitConsumable::query()
            ->with(['visit.installation.customer'])
            ->where('billing_status', BillingStatus::PENDING_INVOICE->value)
            ->orderBy('created_at')
            ->get();
        $groups = [];

        foreach ($lines as $line) {
            $installation = $line->visit->installation;
            $key = (string) $installation->customer_id.'|'.$line->invoice_channel?->value;
            $groups[$key] ??= [
                'customer_id' => $installation->customer_id,
                'customer_name' => ContactName::of($installation->customer) ?? $installation->name,
                'invoice_channel' => $line->invoice_channel?->value,
                'lines' => [],
                'total_net' => 0.0,
            ];
            $groups[$key]['lines'][] = [
                'visit_id' => (string) $line->visit_id,
                'visit_number' => $line->visit->number,
                'description' => $line->description,
                'quantity' => (float) $line->quantity,
                'unit' => $line->unit,
                'unit_price' => (float) $line->unit_price,
                'total_net' => (float) $line->total_net,
            ];
            $groups[$key]['total_net'] = round($groups[$key]['total_net'] + (float) $line->total_net, 2);
        }

        return array_values($groups);
    }
}
