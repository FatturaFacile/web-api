<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\ImportRefusedException;
use Modules\UniversalBankStatementImporter\Domain\Support\SafeRegex;
use Modules\UniversalBankStatementImporter\Models\BankRegexRule;

/**
 * Regex rules of the tenant: listing by profile, saving with the pattern validated, reordering. System rules (no tenant) are read only.
 */
final class RuleService
{
    /**
     * @param  array<string, mixed>  $filters  `profile_id` (rules of the profile and the global ones; `none` = only the global ones), `action_type`, `active`.
     * @return Collection<int, BankRegexRule>
     */
    public function list(array $filters = []): Collection
    {
        $profile = $filters['profile_id'] ?? null;

        return BankRegexRule::query()
            ->when($profile === 'none', fn ($q) => $q->whereNull('bank_import_profile_id'))
            ->when($profile !== null && $profile !== 'none', fn ($q) => $q->where('bank_import_profile_id', $profile))
            ->when($filters['action_type'] ?? null, fn ($q, $v) => $q->where('action_type', $v))
            ->when(isset($filters['active']) && $filters['active'] !== '', fn ($q) => $q->where('is_active', filter_var($filters['active'], FILTER_VALIDATE_BOOLEAN)))
            ->orderBy('priority')
            ->orderBy('created_at')
            ->get();
    }

    public function find(string $id): BankRegexRule
    {
        return BankRegexRule::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): BankRegexRule
    {
        $this->validate($data);

        return BankRegexRule::query()->create($this->attributes($data) + ['learned_from_count' => 0, 'is_learned' => false]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): BankRegexRule
    {
        $rule = $this->editable($id);
        $merged = array_replace([
            'pattern' => $rule->pattern, 'action_type' => $rule->action_type->value, 'target_gl_account_id' => $rule->target_gl_account_id,
            'booking_template' => $rule->booking_template,
        ], $data);
        $this->validate($merged);
        $rule->update($this->attributes($data));

        return $rule->refresh();
    }

    public function delete(string $id): void
    {
        $this->editable($id)->delete();
    }

    /**
     * Sets the priority of the given rules to their position (10, 20, 30...), keeping the gaps open for rules inserted later.
     *
     * @param  list<string>  $ids  Rule ids in the wanted order.
     * @return Collection<int, BankRegexRule>
     */
    public function reorder(array $ids): Collection
    {
        DB::transaction(function () use ($ids): void {
            foreach ($ids as $position => $id) {
                $this->editable($id)->update(['priority' => ($position + 1) * 10]);
            }
        });

        return BankRegexRule::query()->whereIn('id', $ids)->orderBy('priority')->get();
    }

    private function editable(string $id): BankRegexRule
    {
        $rule = $this->find($id);

        if ($rule->tenant_id === null) {
            throw new ImportRefusedException('system_preset_readonly', [], 403);
        }

        return $rule;
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws ImportRefusedException
     */
    private function validate(array $data): void
    {
        SafeRegex::compile((string) ($data['pattern'] ?? ''));

        $action = RuleActionType::from((string) $data['action_type']);
        $bankFee = (($data['booking_template']['category'] ?? null) === 'bank_expense');

        if ($action->postsDirectly() && empty($data['target_gl_account_id']) && ! $bankFee) {
            throw new ImportRefusedException('direct_posting_needs_account');
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        return array_intersect_key($data, array_flip([
            'bank_import_profile_id', 'priority', 'name', 'is_active', 'stop_on_match', 'match_field', 'pattern', 'conditions', 'action_type',
            'extraction_group', 'target_gl_account_id', 'tax_code_id', 'booking_template',
        ]));
    }
}
