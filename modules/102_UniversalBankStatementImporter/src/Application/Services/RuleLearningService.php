<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\ImportRefusedException;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\InvalidRegexException;
use Modules\UniversalBankStatementImporter\Domain\Support\SafeRegex;
use Modules\UniversalBankStatementImporter\Models\BankRegexRule;
use Modules\UniversalBankStatementImporter\Models\ImportedStatementLine;

/**
 * Auto-learning memory. When the user remembers a choice made on a statement line (a rule written from the line, or the account / posting mode set on
 * it) the choice becomes a rule of the profile that later imports apply on their own; remembering the same choice again, or confirming a rule that
 * matched, raises `learned_from_count` instead of creating a duplicate.
 */
final class RuleLearningService
{
    /** Learned rules run after the ones the user wrote (priority 100 by default). */
    public const int LEARNED_PRIORITY = 500;

    /**
     * Remembers the choice made on a line.
     *
     * @param  array<string, mixed>  $choice  `posting_mode`, `target_gl_account_id` and an optional explicit `rule` (match_field, pattern, action_type,
     *                                        extraction_group, target_gl_account_id, name).
     *
     * @throws ImportRefusedException when nothing can be learned from the choice
     */
    public function learn(?string $profileId, ImportedStatementLine $line, array $choice): BankRegexRule
    {
        $spec = isset($choice['rule']) && is_array($choice['rule']) ? $this->explicit($choice['rule'], $choice) : $this->derive($line, $choice);

        try {
            SafeRegex::compile($spec['pattern']);
        } catch (InvalidRegexException $e) {
            throw new ImportRefusedException($e->errorKey);
        }

        $existing = BankRegexRule::query()
            ->where('bank_import_profile_id', $profileId)
            ->where('match_field', $spec['match_field']->value)
            ->where('pattern', $spec['pattern'])
            ->where('action_type', $spec['action_type']->value)
            ->where('target_gl_account_id', $spec['target_gl_account_id'])
            ->first();

        if ($existing instanceof BankRegexRule) {
            $existing->increment('learned_from_count');

            return $existing->refresh();
        }

        return BankRegexRule::query()->create([
            'bank_import_profile_id' => $profileId,
            'priority' => self::LEARNED_PRIORITY,
            'name' => $spec['name'],
            'is_active' => true,
            'stop_on_match' => false,
            'match_field' => $spec['match_field']->value,
            'pattern' => $spec['pattern'],
            'conditions' => null,
            'action_type' => $spec['action_type']->value,
            'extraction_group' => $spec['extraction_group'],
            'target_gl_account_id' => $spec['target_gl_account_id'],
            'learned_from_count' => 1,
            'is_learned' => true,
        ]);
    }

    /**
     * The user confirmed a rule that matched the line: its learning counter goes up.
     */
    public function confirm(string $ruleId): void
    {
        BankRegexRule::query()->whereKey($ruleId)->increment('learned_from_count');
    }

    /**
     * @param  array<string, mixed>  $rule
     * @param  array<string, mixed>  $choice
     * @return array{name: string, match_field: MatchField, pattern: string, action_type: RuleActionType, extraction_group: string|null, target_gl_account_id: string|null}
     */
    private function explicit(array $rule, array $choice): array
    {
        $action = RuleActionType::from((string) $rule['action_type']);
        $target = isset($rule['target_gl_account_id']) ? (string) $rule['target_gl_account_id'] : (isset($choice['target_gl_account_id']) ? (string) $choice['target_gl_account_id'] : null);

        if ($action->postsDirectly() && $target === null) {
            throw new ImportRefusedException('direct_posting_needs_account');
        }

        return [
            'name' => (string) ($rule['name'] ?? 'Learned: '.mb_substr((string) $rule['pattern'], 0, 60)),
            'match_field' => MatchField::from((string) $rule['match_field']),
            'pattern' => (string) $rule['pattern'],
            'action_type' => $action,
            'extraction_group' => isset($rule['extraction_group']) && $rule['extraction_group'] !== '' ? (string) $rule['extraction_group'] : null,
            'target_gl_account_id' => $target,
        ];
    }

    /**
     * A rule that recognises the counterparty (IBAN, else name, else the start of the narrative) and repeats the choice.
     *
     * @param  array<string, mixed>  $choice
     * @return array{name: string, match_field: MatchField, pattern: string, action_type: RuleActionType, extraction_group: string|null, target_gl_account_id: string|null}
     */
    private function derive(ImportedStatementLine $line, array $choice): array
    {
        $mode = PostingMode::tryFrom((string) ($choice['posting_mode'] ?? ''));

        if ($mode === null || $mode === PostingMode::RECONCILIATION_QUEUE) {
            throw new ImportRefusedException('nothing_to_learn');
        }

        $target = isset($choice['target_gl_account_id']) ? (string) $choice['target_gl_account_id'] : null;

        if ($mode === PostingMode::DIRECT_GL && $target === null) {
            throw new ImportRefusedException('direct_posting_needs_account');
        }

        if ($line->counterparty_iban !== null && $line->counterparty_iban !== '') {
            $field = MatchField::COUNTERPARTY_IBAN;
            $text = $line->counterparty_iban;
            $pattern = '^'.preg_quote($text, '~').'$';
        } elseif ($line->counterparty_name !== null && $line->counterparty_name !== '') {
            $field = MatchField::COUNTERPARTY_NAME;
            $text = $line->counterparty_name;
            $pattern = '^'.preg_quote($text, '~').'$';
        } else {
            $text = mb_substr(trim((string) preg_replace('/\s+/u', ' ', (string) $line->description)), 0, 40);

            if ($text === '') {
                throw new ImportRefusedException('nothing_to_learn');
            }

            $field = MatchField::DESCRIPTION;
            $pattern = preg_quote($text, '~');
        }

        return [
            'name' => 'Learned: '.mb_substr($text, 0, 60),
            'match_field' => $field,
            'pattern' => $pattern,
            'action_type' => $mode === PostingMode::IGNORED ? RuleActionType::IGNORE_LINE : RuleActionType::DIRECT_GL_POSTING,
            'extraction_group' => null,
            'target_gl_account_id' => $mode === PostingMode::DIRECT_GL ? $target : null,
        ];
    }
}
