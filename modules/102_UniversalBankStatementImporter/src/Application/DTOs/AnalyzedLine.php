<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\DTOs;

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Rules\RuleOutcome;

/**
 * A movement after the analysis: the parsed line, its anti-duplication hash, the verdict of the rule engine and the posting decision (rules, then the
 * overrides of the user).
 */
final readonly class AnalyzedLine
{
    /**
     * @param  array<string, mixed>|null  $override  The user's choice for this line (`posting_mode`, `target_gl_account_id`, `remember`, `rule`).
     */
    public function __construct(
        public ParsedLine $line,
        public string $hash,
        public bool $duplicate,
        public RuleOutcome $outcome,
        public PostingMode $postingMode,
        public ?string $targetGlAccountId,
        public ?string $feeAmount,
        public ?array $override = null,
    ) {}

    public function hasErrors(): bool
    {
        return $this->line->errors !== [];
    }

    /** A line that is stored: readable and not already imported. */
    public function importable(): bool
    {
        return ! $this->hasErrors() && ! $this->duplicate;
    }
}
