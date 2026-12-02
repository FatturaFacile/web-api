<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\DTOs;

use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;

/**
 * A statement as read from a file: header, balances (null when the format carries none) and movements.
 */
final readonly class ParsedStatement
{
    /**
     * @param  list<ParsedLine>  $lines
     * @param  list<string>  $warnings  Reader findings that do not stop the import (continuity gaps, control totals, unsupported blocks).
     */
    public function __construct(
        public FileFormat $format,
        public ?string $statementNumber,
        public ?string $accountIban,
        public string $currency,
        public ?string $periodFrom,
        public ?string $periodTo,
        public ?string $openingBalance,
        public ?string $closingBalance,
        public array $lines,
        public array $warnings = [],
    ) {}

    /**
     * @param  list<ParsedLine>  $lines
     * @param  list<string>  $warnings
     */
    public function with(?array $lines = null, ?array $warnings = null): self
    {
        return new self(
            $this->format, $this->statementNumber, $this->accountIban, $this->currency, $this->periodFrom, $this->periodTo,
            $this->openingBalance, $this->closingBalance, $lines ?? $this->lines, $warnings ?? $this->warnings,
        );
    }
}
