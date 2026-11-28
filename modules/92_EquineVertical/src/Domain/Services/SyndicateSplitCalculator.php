<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

/**
 * Splits expense lines between the co-owners in proportion to their shares. The net amount and the VAT of each line are allocated separately with the
 * largest remainder method, so the parts of every line add up exactly to the line and the invoices to the total.
 *
 * @phpstan-type ExpenseLine array{id: string, net_cents: int, vat_rate: float}
 * @phpstan-type OwnerPart array{net_cents: int, vat_cents: int}
 */
final class SyndicateSplitCalculator
{
    public function __construct(private readonly ExpenseSplitter $splitter) {}

    /**
     * @param  list<ExpenseLine>  $expenses
     * @param  array<string, int>  $weights  owner id => share in ten-thousandths
     * @return array{lines: array<string, array<string, OwnerPart>>, owners: array<string, array{net_cents: int, vat_cents: int, gross_cents: int}>}
     */
    public function split(array $expenses, array $weights): array
    {
        $lines = [];
        $owners = array_fill_keys(array_keys($weights), ['net_cents' => 0, 'vat_cents' => 0, 'gross_cents' => 0]);

        foreach ($expenses as $expense) {
            $vatCents = (int) round($expense['net_cents'] * $expense['vat_rate'] / 100);
            $net = $this->splitter->allocate($expense['net_cents'], $weights);
            $vat = $this->splitter->allocate($vatCents, $weights);

            foreach ($weights as $owner => $weight) {
                $lines[$expense['id']][$owner] = ['net_cents' => $net[$owner], 'vat_cents' => $vat[$owner]];
                $owners[$owner]['net_cents'] += $net[$owner];
                $owners[$owner]['vat_cents'] += $vat[$owner];
                $owners[$owner]['gross_cents'] += $net[$owner] + $vat[$owner];
            }
        }

        return ['lines' => $lines, 'owners' => $owners];
    }
}
