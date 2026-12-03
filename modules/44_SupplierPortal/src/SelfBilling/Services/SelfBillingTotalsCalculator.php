<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingMath;
use Modules\SupplierPortal\SelfBilling\Support\SourceItem;

/**
 * Totals of a document by VAT rate, in exact decimals. The taxable amount of a rate (and nature) is the sum of the line
 * net amounts, each rounded to two decimals; the VAT is computed once on that sum and rounded to two decimals, as the
 * summary block of an electronic invoice requires.
 */
final class SelfBillingTotalsCalculator
{
    /**
     * @param  list<SourceItem>  $items
     * @return array{total_net: string, total_tax: string, total_gross: string, vat_breakdown: list<array{rate: string, nature: string|null, legal_reference: string|null, taxable: string, tax: string}>}
     */
    public function compute(array $items, ?string $legalReference = null): array
    {
        /** @var array<string, array{rate: string, nature: string|null, taxable: string}> $groups */
        $groups = [];

        foreach ($items as $item) {
            $rate = SelfBillingMath::rate($item->vatRate);
            $nature = Decimal::isZero($rate) ? $item->vatNature : null;
            $key = $rate.'|'.($nature ?? '');
            $groups[$key] ??= ['rate' => $rate, 'nature' => $nature, 'taxable' => '0.00'];
            $groups[$key]['taxable'] = SelfBillingMath::sum($groups[$key]['taxable'], $item->netAmount);
        }

        uasort($groups, static fn (array $a, array $b): int => [Decimal::compare($a['rate'], $b['rate']), strcmp((string) $a['nature'], (string) $b['nature'])] <=> [0, 0]);

        $breakdown = [];
        $net = '0.00';
        $tax = '0.00';

        foreach ($groups as $group) {
            $groupTax = SelfBillingMath::tax($group['taxable'], $group['rate']);
            $breakdown[] = [
                'rate' => $group['rate'],
                'nature' => $group['nature'],
                'legal_reference' => $group['nature'] !== null ? $legalReference : null,
                'taxable' => $group['taxable'],
                'tax' => $groupTax,
            ];
            $net = SelfBillingMath::sum($net, $group['taxable']);
            $tax = SelfBillingMath::sum($tax, $groupTax);
        }

        return [
            'total_net' => $net,
            'total_tax' => $tax,
            'total_gross' => SelfBillingMath::sum($net, $tax),
            'vat_breakdown' => $breakdown,
        ];
    }
}
