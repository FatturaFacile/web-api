<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use Modules\UniversalBankStatementImporter\Domain\Exceptions\InvalidRegexException;
use Modules\UniversalBankStatementImporter\Domain\Rules\RegexRuleEngine;
use Modules\UniversalBankStatementImporter\Domain\Rules\RuleDefinition;
use Modules\UniversalBankStatementImporter\Domain\Rules\RuleSubject;
use Modules\UniversalBankStatementImporter\Domain\Support\SafeRegex;

/**
 * Live regex tester: runs one draft rule (saved or not) on sample lines with the same bounded execution as the import, and reports the match, its
 * position (for highlighting), the capture groups, the extracted references and what the rule would do to the line. Nothing is written.
 */
final class RegexTesterService
{
    public const int MAX_SAMPLES = 500;

    public function __construct(private readonly RegexRuleEngine $engine) {}

    /**
     * @param  array<string, mixed>  $rule  The draft rule (match_field, pattern, action_type, extraction_group, conditions, target_gl_account_id).
     * @param  list<array<string, mixed>>  $samples
     * @return array{valid: bool, error: string|null, error_detail: string|null, results: list<array<string, mixed>>}
     */
    public function test(array $rule, array $samples): array
    {
        $definition = RuleDefinition::fromArray($rule + ['name' => 'draft']);

        try {
            SafeRegex::compile($definition->pattern);
        } catch (InvalidRegexException $e) {
            return ['valid' => false, 'error' => $e->errorKey, 'error_detail' => $e->detail !== '' ? $e->detail : null, 'results' => []];
        }

        $results = [];

        foreach (array_slice($samples, 0, self::MAX_SAMPLES) as $index => $sample) {
            $subject = RuleSubject::fromArray($sample);
            $outcome = $this->engine->evaluate([$definition], $subject);
            $match = $outcome->matches[0] ?? null;

            $results[] = [
                'index' => (int) ($sample['index'] ?? $index),
                'matched' => $match !== null,
                'error' => $outcome->errors[0] ?? null,
                'text' => $subject->text($definition->matchField),
                'matched_text' => $match['matched_text'] ?? null,
                'start' => $match['start'] ?? null,
                'length' => $match['length'] ?? null,
                'groups' => $match['groups'] ?? [],
                'extracted' => $match['extracted'] ?? null,
                'simulated' => $match === null ? null : [
                    'action_type' => $definition->actionType->value,
                    'posting_mode' => $outcome->postingMode->value,
                    'target_gl_account_id' => $outcome->targetGlAccountId,
                    'invoice_ref' => $outcome->extractedInvoiceRef,
                    'qr_scor_ref' => $outcome->extractedQrScorRef,
                    'customer_code' => $outcome->extractedCustomerCode,
                    'fee_amount' => $outcome->feeAmount,
                    'classification' => $outcome->classification,
                ],
            ];
        }

        return ['valid' => true, 'error' => null, 'error_detail' => null, 'results' => $results];
    }
}
