<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Rules;

use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;

/**
 * A rule as the engine runs it: a saved rule or the unsaved draft of the rule tester.
 */
final readonly class RuleDefinition
{
    /**
     * @param  array<string, mixed>  $conditions  `direction` (credit / debit / any), `min_amount` and `max_amount` (on the absolute amount), `currency`.
     * @param  array<string, mixed>  $bookingTemplate  `category`: `bank_expense` books a direct posting without a chosen account to the tenant's configured
     *                                                 bank charges account (a rule without a target account); `description`: free text of the booking.
     */
    public function __construct(
        public ?string $id,
        public string $name,
        public int $priority,
        public bool $stopOnMatch,
        public MatchField $matchField,
        public string $pattern,
        public RuleActionType $actionType,
        public array $conditions = [],
        public ?string $extractionGroup = null,
        public ?string $targetGlAccountId = null,
        public ?string $taxCodeId = null,
        public array $bookingTemplate = [],
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromArray(array $data): self
    {
        return new self(
            isset($data['id']) ? (string) $data['id'] : null,
            (string) ($data['name'] ?? ''),
            (int) ($data['priority'] ?? 100),
            (bool) ($data['stop_on_match'] ?? false),
            MatchField::tryFrom((string) ($data['match_field'] ?? '')) ?? MatchField::ANY,
            (string) ($data['pattern'] ?? ''),
            RuleActionType::from((string) $data['action_type']),
            (array) ($data['conditions'] ?? []),
            isset($data['extraction_group']) && $data['extraction_group'] !== '' ? (string) $data['extraction_group'] : null,
            isset($data['target_gl_account_id']) ? (string) $data['target_gl_account_id'] : null,
            isset($data['tax_code_id']) ? (string) $data['tax_code_id'] : null,
            (array) ($data['booking_template'] ?? []),
        );
    }
}
