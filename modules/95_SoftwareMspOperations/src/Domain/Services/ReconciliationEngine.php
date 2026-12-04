<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Services;

use Modules\SoftwareMspOperations\Domain\Enums\FindingFlag;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Domain\ValueObjects\ReconciliationFinding;

/**
 * Compares the lines of a distributor bill (Microsoft CSP / NCE, Google Workspace, backup, cybersecurity) with the subscriptions billed to the customers.
 * It flags what is paid to the distributor but not billed (a whole customer or some seats), what is billed beyond what the distributor charges, and the
 * lines whose margin fell under the target. The leakage is the money not recovered: the cost of the unbilled units, or the revenue missing to reach the
 * target margin.
 */
final class ReconciliationEngine
{
    /**
     * @param  list<array{id: string, customer_id: string|null, sku: string, quantity: string, unit_cost: string}>  $distributorLines
     * @param  list<array{id: string, customer_id: string, sku: string, quantity: string, unit_price: string, unit_cost: string}>  $subscriptions
     * @return list<ReconciliationFinding>
     */
    public function reconcile(array $distributorLines, array $subscriptions, string $minMarginPercent): array
    {
        $billed = [];
        foreach ($subscriptions as $subscription) {
            $key = $this->key($subscription['customer_id'], $subscription['sku']);
            $billed[$key] = isset($billed[$key])
                ? [...$billed[$key], 'quantity' => Decimal::add($billed[$key]['quantity'], $subscription['quantity'])]
                : $subscription;
        }

        $findings = [];
        $seen = [];

        foreach ($distributorLines as $line) {
            if ($line['customer_id'] === null) {
                $findings[] = $this->finding(FindingFlag::UNMAPPED, $line, null, $line['quantity'], '0', $line['unit_cost'], '0', '0');

                continue;
            }

            $key = $this->key($line['customer_id'], $line['sku']);
            $seen[$key] = true;
            $subscription = $billed[$key] ?? null;

            if ($subscription === null) {
                $cost = Decimal::money(Decimal::mul($line['quantity'], $line['unit_cost'], 8));
                $findings[] = $this->finding(FindingFlag::UNBILLED_CUSTOMER, $line, null, $line['quantity'], '0', $line['unit_cost'], '0', $cost);

                continue;
            }

            $difference = Decimal::sub($line['quantity'], $subscription['quantity']);

            if (Decimal::isPositive($difference)) {
                $leak = Decimal::money(Decimal::mul($difference, $line['unit_cost'], 8));
                $findings[] = $this->finding(FindingFlag::UNBILLED_SEATS, $line, $subscription, $line['quantity'], $subscription['quantity'], $line['unit_cost'], $subscription['unit_price'], $leak);

                continue;
            }

            if (Decimal::isNegative($difference)) {
                $findings[] = $this->finding(FindingFlag::OVER_BILLED, $line, $subscription, $line['quantity'], $subscription['quantity'], $line['unit_cost'], $subscription['unit_price'], '0');

                continue;
            }

            $margin = $this->margin($subscription['unit_price'], $line['unit_cost']);

            if (Decimal::cmp($margin, $minMarginPercent) < 0 && Decimal::isPositive($subscription['unit_price'])) {
                $needed = Decimal::div($line['unit_cost'], Decimal::sub('1', Decimal::div($minMarginPercent, '100', 8), 8), 8);
                $leak = Decimal::money(Decimal::mul(Decimal::sub($needed, $subscription['unit_price'], 8), $line['quantity'], 8));
                $findings[] = $this->finding(FindingFlag::MARGIN_LEAK, $line, $subscription, $line['quantity'], $subscription['quantity'], $line['unit_cost'], $subscription['unit_price'], $leak);

                continue;
            }

            $findings[] = $this->finding(FindingFlag::MATCHED, $line, $subscription, $line['quantity'], $subscription['quantity'], $line['unit_cost'], $subscription['unit_price'], '0');
        }

        // Subscriptions of the vendor that no distributor line covers: billed to the customer, not charged by the distributor in this bill.
        foreach ($billed as $key => $subscription) {
            if (! isset($seen[$key])) {
                $findings[] = new ReconciliationFinding(
                    FindingFlag::OVER_BILLED, null, $subscription['customer_id'], $subscription['id'], $subscription['sku'], '0', $subscription['quantity'],
                    $subscription['unit_cost'], $subscription['unit_price'], '0', Decimal::money(Decimal::mul($subscription['quantity'], $subscription['unit_price'], 8)), '100', '0',
                );
            }
        }

        return $findings;
    }

    /**
     * Margin of a unit as a percentage of the selling price.
     */
    public function margin(string $unitPrice, string $unitCost): string
    {
        if (! Decimal::isPositive($unitPrice)) {
            return '0';
        }

        return Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($unitPrice, $unitCost, 8), $unitPrice, 8), '100', 6), 2);
    }

    private function key(string $customerId, string $sku): string
    {
        return $customerId.'|'.strtolower(trim($sku));
    }

    /**
     * @param  array{id: string, customer_id: string|null, sku: string, quantity: string, unit_cost: string}  $line
     * @param  array{id: string, customer_id: string, sku: string, quantity: string, unit_price: string, unit_cost: string}|null  $subscription
     */
    private function finding(FindingFlag $flag, array $line, ?array $subscription, string $distributorQuantity, string $billedQuantity, string $unitCost, string $unitPrice, string $leak): ReconciliationFinding
    {
        $cost = Decimal::money(Decimal::mul($distributorQuantity, $unitCost, 8));
        $revenue = Decimal::money(Decimal::mul($billedQuantity, $unitPrice, 8));

        return new ReconciliationFinding(
            $flag, $line['id'], $line['customer_id'], $subscription['id'] ?? null, $line['sku'], $distributorQuantity, $billedQuantity, $unitCost, $unitPrice, $cost, $revenue,
            Decimal::isPositive($revenue) ? Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($revenue, Decimal::mul($billedQuantity, $unitCost, 8), 8), $revenue, 8), '100', 6), 2) : '0',
            $leak,
        );
    }
}
