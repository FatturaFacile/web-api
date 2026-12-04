<?php

declare(strict_types=1);

namespace App\Domain\Procurement\PurchaseRequisition\Services;

use Modules\Procurement\Support\Decimal;

/**
 * Pure grouping of requisition lines that describe the same item (SKU, description and unit of measure, optionally
 * split further by a discriminator such as cost center / project) so they can be sourced as a single document line.
 * Groups keep the order of their first member; quantities are summed and the earliest requested date wins.
 */
final class MatchingLineConsolidator
{
    /**
     * @param  list<array{sku: ?string, description: string, uom: string, quantity: string, date: ?string, reference: string, discriminator?: string}>  $lines
     * @return list<array{members: list<int>, quantity: string, earliest_date: ?string, references: list<string>}>
     */
    public function group(array $lines): array
    {
        /** @var array<string, array{members: list<int>, quantity: string, earliest_date: ?string, references: list<string>}> $groups */
        $groups = [];

        foreach ($lines as $index => $line) {
            $key = strtolower(trim((string) ($line['sku'] ?? ''))).'|'.strtolower(trim($line['description'])).'|'.strtoupper(trim($line['uom'])).'|'.($line['discriminator'] ?? '');

            if (! isset($groups[$key])) {
                $groups[$key] = [
                    'members' => [$index],
                    'quantity' => Decimal::of($line['quantity'], 4),
                    'earliest_date' => $line['date'],
                    'references' => [$line['reference']],
                ];

                continue;
            }

            $groups[$key]['members'][] = $index;
            $groups[$key]['quantity'] = Decimal::add($groups[$key]['quantity'], $line['quantity'], 4);
            $groups[$key]['references'][] = $line['reference'];

            if ($line['date'] !== null && ($groups[$key]['earliest_date'] === null || $line['date'] < $groups[$key]['earliest_date'])) {
                $groups[$key]['earliest_date'] = $line['date'];
            }
        }

        return array_values($groups);
    }
}
