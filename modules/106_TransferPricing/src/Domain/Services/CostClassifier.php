<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Services;

use Modules\TransferPricing\Domain\Enums\CostClassification;

/**
 * Classifies a cost of the provider for the cost plus base (OECD Guidelines chapter VII):
 *  - shareholder activities (board of the parent, group consolidation, investor relations) are never recharged: SHAREHOLDER_COST_EXCLUDED;
 *  - third party costs incurred strictly on behalf of the subsidiaries are recharged at cost, without mark-up: PASS_THROUGH_NO_MARKUP;
 *  - every other cost is the eligible base the contractual mark-up applies to (direct labour and material: ELIGIBLE_DIRECT, the rest: ELIGIBLE_INDIRECT).
 * The explicit rules of the agreement win over the keywords.
 */
final readonly class CostClassifier
{
    private const array DIRECT_NATURES = ['direct_material', 'direct_labor'];

    /**
     * @param  list<string>  $shareholderKeywords
     * @param  list<string>  $passThroughKeywords
     */
    public function __construct(private array $shareholderKeywords = [], private array $passThroughKeywords = []) {}

    /**
     * @param  array{cost_center_id?: string|null, nature_type?: string|null, source_type?: string|null, account_code?: string|null, description?: string|null}  $entry
     * @param  list<array<string, mixed>>  $rules  each: {match: {cost_center_id?, nature_type?, source_type?, account_code?, keyword?}, classification}
     */
    public function classify(array $entry, array $rules = []): CostClassification
    {
        foreach ($rules as $rule) {
            $classification = CostClassification::tryFrom((string) ($rule['classification'] ?? ''));
            $match = $rule['match'] ?? null;

            if ($classification !== null && is_array($match) && $match !== [] && $this->matches($entry, $match)) {
                return $classification;
            }
        }

        $text = mb_strtolower((string) ($entry['description'] ?? ''));

        if ($this->containsAny($text, $this->shareholderKeywords)) {
            return CostClassification::SHAREHOLDER_COST_EXCLUDED;
        }

        if ($this->containsAny($text, $this->passThroughKeywords)) {
            return CostClassification::PASS_THROUGH_NO_MARKUP;
        }

        return in_array((string) ($entry['nature_type'] ?? ''), self::DIRECT_NATURES, true) ? CostClassification::ELIGIBLE_DIRECT : CostClassification::ELIGIBLE_INDIRECT;
    }

    /**
     * @param  array<string, mixed>  $entry
     * @param  array<string, mixed>  $match
     */
    private function matches(array $entry, array $match): bool
    {
        foreach ($match as $field => $expected) {
            if ($field === 'keyword') {
                if (! $this->containsAny(mb_strtolower((string) ($entry['description'] ?? '')), [(string) $expected])) {
                    return false;
                }

                continue;
            }

            if (! in_array($field, ['cost_center_id', 'nature_type', 'source_type', 'account_code'], true) || (string) ($entry[$field] ?? '') !== (string) $expected) {
                return false;
            }
        }

        return true;
    }

    /**
     * @param  list<string>  $needles
     */
    private function containsAny(string $haystack, array $needles): bool
    {
        foreach ($needles as $needle) {
            $needle = mb_strtolower(trim($needle));

            if ($needle !== '' && str_contains($haystack, $needle)) {
                return true;
            }
        }

        return false;
    }
}
