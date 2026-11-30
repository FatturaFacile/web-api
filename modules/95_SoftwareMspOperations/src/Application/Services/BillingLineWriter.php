<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Modules\SoftwareMspOperations\Domain\Enums\BillingLineKind;
use Modules\SoftwareMspOperations\Domain\Enums\BillingLineStatus;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Models\MspBillingLine;

/**
 * The only writer of the lines staged for the customer invoice. Staging is idempotent: a source key (seat fee of a period, seat change, SLA credit) is staged
 * once, so a repeated run or a retried request never doubles a charge.
 */
final class BillingLineWriter
{
    /**
     * @param  array{customer_id: string|null, description: string, quantity: string, unit_price: string, tax_rate: string, currency: string, period_start?: string|null, period_end?: string|null, cloud_subscription_id?: string|null, msp_contract_id?: string|null, seat_event_id?: string|null}  $line
     */
    public function stage(BillingLineKind $kind, string $sourceKey, array $line, ?string $userId = null): MspBillingLine
    {
        $existing = MspBillingLine::query()->where('source_key', $sourceKey)->first();

        if ($existing !== null) {
            return $existing;
        }

        return MspBillingLine::query()->create([
            'customer_id' => $line['customer_id'],
            'cloud_subscription_id' => $line['cloud_subscription_id'] ?? null,
            'msp_contract_id' => $line['msp_contract_id'] ?? null,
            'seat_event_id' => $line['seat_event_id'] ?? null,
            'kind' => $kind,
            'status' => BillingLineStatus::PENDING,
            'description' => mb_substr($line['description'], 0, 300),
            'quantity' => $line['quantity'],
            'unit_price' => $line['unit_price'],
            'tax_rate' => $line['tax_rate'],
            'net_amount' => Decimal::money(Decimal::mul($line['quantity'], $line['unit_price'], 8)),
            'currency' => $line['currency'],
            'period_start' => $line['period_start'] ?? null,
            'period_end' => $line['period_end'] ?? null,
            'source_key' => $sourceKey,
            'created_by' => $userId,
        ]);
    }

    /**
     * A line whose amount is already known (a pro-rata result), not quantity x price.
     *
     * @param  array{customer_id: string|null, description: string, quantity: string, unit_price: string, tax_rate: string, currency: string, period_start?: string|null, period_end?: string|null, cloud_subscription_id?: string|null, msp_contract_id?: string|null, seat_event_id?: string|null}  $line
     */
    public function stageAmount(BillingLineKind $kind, string $sourceKey, array $line, string $netAmount, ?string $userId = null): MspBillingLine
    {
        $created = $this->stage($kind, $sourceKey, $line, $userId);

        if (Decimal::cmp((string) $created->getRawOriginal('net_amount'), $netAmount, 2) !== 0) {
            $created->forceFill(['net_amount' => Decimal::money($netAmount)])->save();
        }

        return $created;
    }
}
