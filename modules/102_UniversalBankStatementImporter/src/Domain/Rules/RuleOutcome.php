<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Rules;

use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;

/**
 * What the rule engine decided for one movement.
 */
final readonly class RuleOutcome
{
    /**
     * @param  list<array{rule_id: string|null, name: string, action_type: string, matched_text: string, start: int, length: int, groups: array<int, string|null>, extracted: string|null}>  $matches
     * @param  list<string>  $errors  Rules that could not run (invalid pattern, limit exceeded): `rule name: reason`.
     */
    public function __construct(
        public PostingMode $postingMode = PostingMode::RECONCILIATION_QUEUE,
        public ?string $matchedRuleId = null,
        public ?string $targetGlAccountId = null,
        public ?string $taxCodeId = null,
        public ?string $extractedInvoiceRef = null,
        public ?string $extractedQrScorRef = null,
        public ?string $extractedCustomerCode = null,
        public ?string $feeAmount = null,
        public ?string $classification = null,
        public array $matches = [],
        public array $errors = [],
    ) {}

    public function matched(): bool
    {
        return $this->matches !== [];
    }
}
