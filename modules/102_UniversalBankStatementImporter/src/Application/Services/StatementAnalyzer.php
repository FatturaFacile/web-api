<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use Modules\Treasury\Models\BankAccount;
use Modules\UniversalBankStatementImporter\Application\DTOs\AnalysisResult;
use Modules\UniversalBankStatementImporter\Application\DTOs\AnalyzedLine;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedStatement;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\ImportRefusedException;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Parsers\FormatDetector;
use Modules\UniversalBankStatementImporter\Domain\Parsers\ParserRegistry;
use Modules\UniversalBankStatementImporter\Domain\Rules\RegexRuleEngine;
use Modules\UniversalBankStatementImporter\Domain\Rules\RuleDefinition;
use Modules\UniversalBankStatementImporter\Domain\Rules\RuleOutcome;
use Modules\UniversalBankStatementImporter\Domain\Rules\RuleSubject;
use Modules\UniversalBankStatementImporter\Domain\Support\BalanceVerifier;
use Modules\UniversalBankStatementImporter\Domain\Support\Money;
use Modules\UniversalBankStatementImporter\Domain\Support\StatementDeduplicationHash;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;
use Modules\UniversalBankStatementImporter\Models\ImportedStatementLine;

/**
 * The read side of the engine, shared by the preview and the commit: detect the format, read the file with the profile's settings, merge its statements,
 * hash every movement, find the ones the account already holds, run the rules (dry run: nothing is written), apply the user's overrides and verify the
 * balances.
 */
final class StatementAnalyzer
{
    public function __construct(
        private readonly FormatDetector $detector,
        private readonly ParserRegistry $parsers,
        private readonly StatementMerger $merger,
        private readonly RegexRuleEngine $engine,
        private readonly RuleRepository $rules,
    ) {}

    /**
     * @param  array<string, mixed>  $configOverride  Reader settings sent with the request; they win over the profile's.
     * @param  array<int, array<string, mixed>>  $overrides  The user's per line choices keyed by line number (commit).
     *
     * @throws ImportRefusedException
     * @throws StatementParseException
     */
    public function analyze(string $content, string $fileName, BankAccount $account, ?BankImportProfile $profile, array $configOverride = [], ?FileFormat $formatHint = null, array $overrides = [], string $tolerance = '0.00'): AnalysisResult
    {
        $format = $formatHint ?? $this->detector->detect($content, $fileName);

        if ($profile !== null && $profile->file_format->isTabular() !== $format->isTabular()) {
            throw new ImportRefusedException('profile_format_mismatch', ['profile' => $profile->name, 'format' => $format->value]);
        }

        $config = ParserConfig::fromArray(array_replace($profile === null ? [] : $profile->parser_config, $configOverride));
        $context = new ParserContext($config, (string) $account->currency, trim($account->iban) !== '' ? $account->iban : null);
        $statements = $this->parsers->for($format)->parse($content, $context);
        $statement = $this->merger->merge($statements, trim($account->iban) !== '' ? $account->iban : null, (string) $account->currency);

        $valid = array_values(array_filter($statement->lines, static fn (ParsedLine $l): bool => $l->errors === []));
        $hashes = StatementDeduplicationHash::forLines((string) $account->id, $valid);
        $known = $this->knownHashes((string) $account->id, $hashes);
        $rules = $this->rules->activeFor($profile);
        $byHash = array_combine(array_map(static fn (ParsedLine $l): int => $l->lineNumber, $valid), $hashes) ?: [];
        $analyzed = [];

        foreach ($statement->lines as $line) {
            $hash = $byHash[$line->lineNumber] ?? '';
            $analyzed[] = $line->errors !== []
                ? new AnalyzedLine($line, '', false, new RuleOutcome, PostingMode::RECONCILIATION_QUEUE, null, $line->feeAmount)
                : $this->analyzeLine($line, $hash, isset($known[$hash]), $rules, $overrides[$line->lineNumber] ?? null);
        }

        $balance = BalanceVerifier::verify($statement->openingBalance, $statement->closingBalance, $valid, $tolerance);
        $accountMatches = $this->accountMatches($statement, $account);
        $currencyMatches = strtoupper($statement->currency) === strtoupper((string) $account->currency);

        return new AnalysisResult(
            format: $format,
            statement: $statement,
            fileName: $fileName,
            fileHash: hash('sha256', $content),
            lines: $analyzed,
            balance: $balance,
            warnings: $this->warnings($statement, $accountMatches, $currencyMatches, $analyzed),
            accountMatches: $accountMatches,
            currencyMatches: $currencyMatches,
        );
    }

    /**
     * @param  list<RuleDefinition>  $rules
     * @param  array<string, mixed>|null  $override
     */
    private function analyzeLine(ParsedLine $line, string $hash, bool $duplicate, array $rules, ?array $override): AnalyzedLine
    {
        $outcome = $this->engine->evaluate($rules, RuleSubject::fromLine($line));
        $mode = $outcome->postingMode;
        $target = $outcome->targetGlAccountId;

        if ($override !== null && isset($override['posting_mode'])) {
            $mode = PostingMode::from((string) $override['posting_mode']);
            $target = $mode === PostingMode::DIRECT_GL ? (isset($override['target_gl_account_id']) ? (string) $override['target_gl_account_id'] : $target) : null;

            if ($mode === PostingMode::DIRECT_GL && $target === null) {
                throw new ImportRefusedException('direct_posting_needs_account', ['line' => $line->lineNumber]);
            }
        }

        $fee = $line->feeAmount ?? $outcome->feeAmount;

        return new AnalyzedLine($line, $hash, $duplicate, $outcome, $mode, $target, $fee !== null ? Money::amount($fee) : null, $override);
    }

    /**
     * @param  list<string>  $hashes
     * @return array<string, true>
     */
    private function knownHashes(string $accountId, array $hashes): array
    {
        $known = [];

        foreach (array_chunk(array_values(array_unique($hashes)), 500) as $chunk) {
            foreach (ImportedStatementLine::query()->where('bank_account_id', $accountId)->whereIn('deduplication_hash', $chunk)->pluck('deduplication_hash') as $hash) {
                $known[(string) $hash] = true;
            }
        }

        return $known;
    }

    private function accountMatches(ParsedStatement $statement, BankAccount $account): ?bool
    {
        if ($statement->accountIban === null || trim($account->iban) === '') {
            return null;
        }

        $clean = static fn (string $iban): string => strtoupper((string) preg_replace('/\s+/', '', $iban));

        return $clean($statement->accountIban) === $clean((string) $account->iban);
    }

    /**
     * @param  list<AnalyzedLine>  $lines
     * @return list<string>
     */
    private function warnings(ParsedStatement $statement, ?bool $accountMatches, bool $currencyMatches, array $lines): array
    {
        $warnings = $statement->warnings;

        if ($accountMatches === false) {
            $warnings[] = 'account_mismatch';
        }

        if (! $currencyMatches) {
            $warnings[] = 'currency_mismatch:'.$statement->currency;
        }

        if ($statement->openingBalance === null || $statement->closingBalance === null) {
            $warnings[] = 'balance_not_in_file';
        }

        foreach ($lines as $line) {
            foreach ($line->outcome->errors as $error) {
                $warnings[] = 'rule_error:'.$error;
            }
        }

        return array_values(array_unique($warnings));
    }
}
