<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Services;

use Modules\SupplierCatalog\Domain\Enums\DiscountRuleType;
use Modules\SupplierCatalog\Domain\Values\DiscountRule;

/**
 * Finds the commercial terms of an article among the discount rules of its supplier. Precedence: discount family (first the family of the
 * article's brand "BRAND:FAMILY", then the bare family code), then manufacturer, then merchandise group; among the rules of one code the valid
 * one with the latest start date wins.
 */
final class DiscountResolver
{
    /**
     * @var array<string, list<array{rule: DiscountRule, from: string, until: string}>>
     */
    private array $index = [];

    /**
     * @param  iterable<array<string, mixed>|object>  $rows  rows of supplier_discount_matrices
     */
    public function __construct(iterable $rows = [])
    {
        foreach ($rows as $row) {
            $row = (array) $row;

            if (array_key_exists('is_active', $row) && ! (bool) $row['is_active']) {
                continue;
            }

            $this->index[$this->key((string) $row['rule_type'], (string) $row['code'])][] = [
                'rule' => new DiscountRule(
                    (float) ($row['discount_1'] ?? 0),
                    (float) ($row['discount_2'] ?? 0),
                    (float) ($row['discount_3'] ?? 0),
                    isset($row['net_override_price']) ? (float) $row['net_override_price'] : null,
                    isset($row['multiplier_override']) ? (int) $row['multiplier_override'] : null,
                ),
                'from' => (string) ($row['valid_from'] ?? '') === '' ? '0000-00-00' : substr((string) $row['valid_from'], 0, 10),
                'until' => (string) ($row['valid_until'] ?? '') === '' ? '9999-12-31' : substr((string) $row['valid_until'], 0, 10),
            ];
        }
    }

    public function isEmpty(): bool
    {
        return $this->index === [];
    }

    /**
     * @param  list<string|null>  $manufacturers  codes or names under which the rules may know the manufacturer
     */
    public function resolve(?string $family, array $manufacturers, ?string $group, string $onDate): ?DiscountRule
    {
        $candidates = [];

        if ($family !== null && $family !== '') {
            foreach ($manufacturers as $manufacturer) {
                if ($manufacturer !== null && $manufacturer !== '') {
                    $candidates[] = [DiscountRuleType::FAMILY->value, $manufacturer.':'.$family];
                }
            }

            $candidates[] = [DiscountRuleType::FAMILY->value, $family];
        }

        foreach ($manufacturers as $manufacturer) {
            if ($manufacturer !== null && $manufacturer !== '') {
                $candidates[] = [DiscountRuleType::MANUFACTURER->value, $manufacturer];
            }
        }

        if ($group !== null && $group !== '') {
            $candidates[] = [DiscountRuleType::MERCHANDISE_GROUP->value, $group];
        }

        foreach ($candidates as [$type, $code]) {
            $rule = $this->valid($this->index[$this->key($type, $code)] ?? [], $onDate);

            if ($rule !== null) {
                return $rule;
            }
        }

        return null;
    }

    /**
     * @param  list<array{rule: DiscountRule, from: string, until: string}>  $entries
     */
    private function valid(array $entries, string $onDate): ?DiscountRule
    {
        $best = null;

        foreach ($entries as $entry) {
            if ($entry['from'] <= $onDate && $onDate <= $entry['until'] && ($best === null || $entry['from'] > $best['from'])) {
                $best = $entry;
            }
        }

        return $best['rule'] ?? null;
    }

    private function key(string $type, string $code): string
    {
        return $type.'|'.mb_strtoupper(trim($code));
    }
}
