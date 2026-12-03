<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use Illuminate\Database\Eloquent\Builder;
use Modules\UniversalBankStatementImporter\Domain\Rules\RuleDefinition;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;
use Modules\UniversalBankStatementImporter\Models\BankRegexRule;

/**
 * The rules that apply to an import: those of the chosen profile, the ones without a profile (every profile of the tenant) and the global system rules,
 * active only, in execution order.
 */
final class RuleRepository
{
    /**
     * @return list<RuleDefinition>
     */
    public function activeFor(?BankImportProfile $profile): array
    {
        return array_values($this->query($profile)
            ->where('is_active', true)
            ->orderBy('priority')
            ->orderBy('created_at')
            ->get()
            ->map(static fn (BankRegexRule $rule): RuleDefinition => self::definition($rule))
            ->all());
    }

    public static function definition(BankRegexRule $rule): RuleDefinition
    {
        return new RuleDefinition(
            (string) $rule->id, $rule->name, $rule->priority, $rule->stop_on_match, $rule->match_field, $rule->pattern, $rule->action_type,
            $rule->conditions ?? [], $rule->extraction_group, $rule->target_gl_account_id, $rule->tax_code_id, $rule->booking_template ?? [],
        );
    }

    /**
     * Rules to list on screen: all of the scope, active or not.
     *
     * @return Builder<BankRegexRule>
     */
    public function query(?BankImportProfile $profile): Builder
    {
        return BankRegexRule::query()->where(function (Builder $query) use ($profile): void {
            $query->whereNull('bank_import_profile_id');

            if ($profile !== null) {
                $query->orWhere('bank_import_profile_id', $profile->id);
            }
        });
    }
}
