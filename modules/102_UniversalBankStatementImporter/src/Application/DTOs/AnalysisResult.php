<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\DTOs;

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedStatement;
use Modules\UniversalBankStatementImporter\Domain\Enums\BalanceStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;

/**
 * The complete reading of an uploaded file for one bank account: what a preview shows and a commit stores.
 */
final readonly class AnalysisResult
{
    /**
     * @param  list<AnalyzedLine>  $lines
     * @param  array{status: BalanceStatus, opening_balance: string|null, closing_balance: string|null, calculated_closing_balance: string|null, discrepancy: string|null, verified: bool|null}  $balance
     * @param  list<string>  $warnings  Codes (`code` or `code:detail`), translated by the client.
     */
    public function __construct(
        public FileFormat $format,
        public ParsedStatement $statement,
        public string $fileName,
        public string $fileHash,
        public array $lines,
        public array $balance,
        public array $warnings,
        public ?bool $accountMatches,
        public bool $currencyMatches,
    ) {}

    public function countImportable(): int
    {
        return count(array_filter($this->lines, static fn (AnalyzedLine $l): bool => $l->importable()));
    }

    public function countDuplicates(): int
    {
        return count(array_filter($this->lines, static fn (AnalyzedLine $l): bool => $l->duplicate));
    }

    public function countErrors(): int
    {
        return count(array_filter($this->lines, static fn (AnalyzedLine $l): bool => $l->hasErrors()));
    }
}
