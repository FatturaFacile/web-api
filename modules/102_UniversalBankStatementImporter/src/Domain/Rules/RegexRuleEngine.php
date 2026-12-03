<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Rules;

use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\InvalidRegexException;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;
use Modules\UniversalBankStatementImporter\Domain\Support\Money;
use Modules\UniversalBankStatementImporter\Domain\Support\NumberParser;
use Modules\UniversalBankStatementImporter\Domain\Support\ReferenceExtractor;
use Modules\UniversalBankStatementImporter\Domain\Support\SafeRegex;

/**
 * Runs the ordered rules on a movement. The Swiss QR reference and the ISO 11649 creditor reference are always looked for first (valid check digit
 * only); the rules then refine or override the result in ascending priority until one with `stop_on_match` matches. The first rule that decides how the
 * line is posted (direct ledger posting, FX difference, ignore) wins; later rules still extract references.
 */
final class RegexRuleEngine
{
    /**
     * @param  list<RuleDefinition>  $rules
     */
    public function evaluate(array $rules, RuleSubject $subject): RuleOutcome
    {
        usort($rules, static fn (RuleDefinition $a, RuleDefinition $b): int => $a->priority <=> $b->priority);

        $found = ReferenceExtractor::find($subject->text(MatchField::ANY));
        $state = [
            'mode' => PostingMode::RECONCILIATION_QUEUE, 'rule' => null, 'gl' => null, 'tax' => null, 'invoice' => null,
            'qr' => $found['qr_reference'] ?? $found['scor_reference'], 'customer' => null, 'fee' => null, 'classification' => null,
            'decided' => false,
        ];
        $matches = [];
        $errors = [];

        foreach ($rules as $rule) {
            if (! $this->conditionsHold($rule, $subject)) {
                continue;
            }

            try {
                $match = SafeRegex::match($rule->pattern, $subject->text($rule->matchField));
            } catch (InvalidRegexException $e) {
                $errors[] = $rule->name.': '.$e->errorKey;

                continue;
            }

            if ($match === null) {
                continue;
            }

            $extracted = SafeRegex::extract($match, $rule->extractionGroup);
            $matches[] = [
                'rule_id' => $rule->id, 'name' => $rule->name, 'action_type' => $rule->actionType->value, 'matched_text' => $match['text'],
                'start' => $match['start'], 'length' => $match['length'], 'groups' => $match['groups'], 'extracted' => $extracted,
            ];
            $state['rule'] ??= $rule->id;
            $this->apply($rule, $extracted, $state);

            if ($rule->stopOnMatch) {
                break;
            }
        }

        return new RuleOutcome(
            postingMode: $state['mode'],
            matchedRuleId: $state['rule'],
            targetGlAccountId: $state['gl'],
            taxCodeId: $state['tax'],
            extractedInvoiceRef: $state['invoice'],
            extractedQrScorRef: $state['qr'],
            extractedCustomerCode: $state['customer'],
            feeAmount: $state['fee'],
            classification: $state['classification'],
            matches: $matches,
            errors: $errors,
        );
    }

    /**
     * @param  array<string, mixed>  $state
     */
    private function apply(RuleDefinition $rule, ?string $value, array &$state): void
    {
        switch ($rule->actionType) {
            case RuleActionType::EXTRACT_INVOICE_REF:
                $state['invoice'] = $value ?? $state['invoice'];
                break;
            case RuleActionType::EXTRACT_QR_SCOR_REF:
                $state['qr'] = $value !== null ? strtoupper(str_replace(' ', '', $value)) : $state['qr'];
                break;
            case RuleActionType::EXTRACT_CUSTOMER_CODE:
                $state['customer'] = $value ?? $state['customer'];
                break;
            case RuleActionType::EXTRACT_BANK_FEE:
                $fee = $this->fee($value);
                $state['fee'] = $fee ?? $state['fee'];
                $state['classification'] ??= 'bank_fee';
                break;
            case RuleActionType::DIRECT_GL_POSTING:
            case RuleActionType::FX_DIFFERENCE:
                // Without a chosen account only a bank charge can be posted: it goes to the bank charges account the tenant configured.
                $isBankFee = ($rule->bookingTemplate['category'] ?? null) === 'bank_expense';

                if (! $state['decided'] && ($rule->targetGlAccountId !== null || $isBankFee)) {
                    $state['mode'] = PostingMode::DIRECT_GL;
                    $state['gl'] = $rule->targetGlAccountId;
                    $state['tax'] = $rule->taxCodeId;
                    $state['decided'] = true;
                    $state['classification'] = $rule->actionType === RuleActionType::FX_DIFFERENCE ? 'fx_difference' : ($isBankFee ? 'bank_fee' : 'direct_gl');
                }
                break;
            case RuleActionType::IGNORE_LINE:
                if (! $state['decided']) {
                    $state['mode'] = PostingMode::IGNORED;
                    $state['decided'] = true;
                    $state['classification'] = 'ignored';
                }
                break;
        }
    }

    private function fee(?string $value): ?string
    {
        if ($value === null) {
            return null;
        }

        try {
            $number = NumberParser::parse($value);
        } catch (StatementParseException) {
            return null;
        }

        return $number === null || bccomp($number, '0', 8) === 0 ? null : Money::abs($number);
    }

    private function conditionsHold(RuleDefinition $rule, RuleSubject $subject): bool
    {
        $conditions = $rule->conditions;
        $direction = (string) ($conditions['direction'] ?? 'any');
        $credit = bccomp($subject->amount, '0', 4) >= 0;

        if (($direction === 'credit' && ! $credit) || ($direction === 'debit' && $credit)) {
            return false;
        }

        $absolute = Money::abs($subject->amount);

        if (isset($conditions['min_amount']) && is_numeric($conditions['min_amount']) && Money::compare($absolute, (string) $conditions['min_amount']) < 0) {
            return false;
        }

        if (isset($conditions['max_amount']) && is_numeric($conditions['max_amount']) && Money::compare($absolute, (string) $conditions['max_amount']) > 0) {
            return false;
        }

        $currency = strtoupper((string) ($conditions['currency'] ?? ''));

        return $currency === '' || $subject->currency === '' || $currency === $subject->currency;
    }
}
