<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\ImportRefusedException;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;
use Modules\UniversalBankStatementImporter\Models\BankRegexRule;

/**
 * Import profiles of the tenant and the system presets: listing, saving, cloning a preset (with its rules), export and import as a JSON document.
 * System presets are read only.
 */
final class ProfileService
{
    public const int EXPORT_VERSION = 1;

    /**
     * @param  array<string, mixed>  $filters  `provider_type`, `file_format`, `bank_account_id`, `active`, `search`.
     * @return Collection<int, BankImportProfile>
     */
    public function list(array $filters = []): Collection
    {
        return BankImportProfile::query()
            ->when($filters['provider_type'] ?? null, fn ($q, $v) => $q->where('provider_type', $v))
            ->when($filters['file_format'] ?? null, fn ($q, $v) => $q->where('file_format', $v))
            ->when($filters['bank_account_id'] ?? null, fn ($q, $v) => $q->where(fn ($w) => $w->where('bank_account_id', $v)->orWhereNull('bank_account_id')))
            ->when(isset($filters['active']) && $filters['active'] !== '', fn ($q) => $q->where('is_active', filter_var($filters['active'], FILTER_VALIDATE_BOOLEAN)))
            ->when($filters['search'] ?? null, fn ($q, $v) => $q->where(fn ($w) => $w->whereRaw('LOWER(name) LIKE ?', ['%'.mb_strtolower((string) $v).'%'])->orWhereRaw('LOWER(code) LIKE ?', ['%'.mb_strtolower((string) $v).'%'])))
            ->orderByDesc('is_system_preset')
            ->orderBy('name')
            ->get();
    }

    public function find(string $id): BankImportProfile
    {
        return BankImportProfile::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): BankImportProfile
    {
        $this->assertCodeFree((string) $data['code']);

        return BankImportProfile::query()->create($this->attributes($data) + [
            'is_system_preset' => false,
            'created_by' => $userId,
            'updated_by' => $userId,
        ]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): BankImportProfile
    {
        $profile = $this->editable($id);

        if (isset($data['code']) && $data['code'] !== $profile->code) {
            $this->assertCodeFree((string) $data['code']);
        }

        $profile->update($this->attributes($data) + ['updated_by' => $userId]);

        return $profile->refresh();
    }

    public function delete(string $id): void
    {
        $profile = $this->editable($id);

        DB::transaction(function () use ($profile): void {
            $profile->rules()->delete();
            $profile->delete();
        });
    }

    /**
     * A tenant copy of a profile (typically a system preset) with its rules, to adapt it to the company's export.
     */
    public function cloneProfile(string $id, ?string $name, ?string $bankAccountId, ?string $userId): BankImportProfile
    {
        $source = $this->find($id);

        return DB::transaction(function () use ($source, $name, $bankAccountId, $userId): BankImportProfile {
            $copy = BankImportProfile::query()->create([
                'bank_account_id' => $bankAccountId ?? ($source->is_system_preset ? null : $source->bank_account_id),
                'code' => $this->freeCode($source->code),
                'name' => $name ?? $source->name,
                'description' => $source->description,
                'provider_type' => $source->provider_type,
                'file_format' => $source->file_format,
                'is_system_preset' => false,
                'is_active' => true,
                'parser_config' => $source->parser_config,
                'created_by' => $userId,
                'updated_by' => $userId,
            ]);

            foreach (BankRegexRule::query()->where('bank_import_profile_id', $source->id)->orderBy('priority')->get() as $rule) {
                BankRegexRule::query()->create([
                    'bank_import_profile_id' => $copy->id,
                    'priority' => $rule->priority,
                    'name' => $rule->name,
                    'is_active' => $rule->is_active,
                    'stop_on_match' => $rule->stop_on_match,
                    'match_field' => $rule->match_field->value,
                    'pattern' => $rule->pattern,
                    'conditions' => $rule->conditions,
                    'action_type' => $rule->action_type->value,
                    'extraction_group' => $rule->extraction_group,
                    'target_gl_account_id' => $rule->target_gl_account_id,
                    'tax_code_id' => $rule->tax_code_id,
                    'booking_template' => $rule->booking_template,
                    'learned_from_count' => 0,
                    'is_learned' => false,
                ]);
            }

            return $copy;
        });
    }

    /**
     * The profile and its rules as a portable document. Ledger accounts are not exported (the ids belong to the company): the importing company
     * assigns them again.
     *
     * @return array<string, mixed>
     */
    public function export(string $id): array
    {
        $profile = $this->find($id);

        return [
            'version' => self::EXPORT_VERSION,
            'profile' => [
                'code' => $profile->code,
                'name' => $profile->name,
                'description' => $profile->description,
                'provider_type' => $profile->provider_type->value,
                'file_format' => $profile->file_format->value,
                'parser_config' => $profile->config()->toArray(),
            ],
            'rules' => BankRegexRule::query()->where('bank_import_profile_id', $profile->id)->orderBy('priority')->get()->map(static fn (BankRegexRule $rule): array => [
                'name' => $rule->name,
                'priority' => $rule->priority,
                'is_active' => $rule->is_active,
                'stop_on_match' => $rule->stop_on_match,
                'match_field' => $rule->match_field->value,
                'pattern' => $rule->pattern,
                'conditions' => $rule->conditions,
                'action_type' => $rule->action_type->value,
                'extraction_group' => $rule->extraction_group,
                'booking_template' => $rule->booking_template,
            ])->all(),
        ];
    }

    /**
     * Creates a profile and its rules from an exported document. Rules that need a ledger account come in inactive.
     *
     * @param  array<string, mixed>  $document
     */
    public function import(array $document, ?string $userId): BankImportProfile
    {
        $profile = $document['profile'] ?? null;

        if (! is_array($profile) || ! isset($profile['name'], $profile['provider_type'], $profile['file_format'], $profile['parser_config'])) {
            throw new ImportRefusedException('import_payload_invalid');
        }

        return DB::transaction(function () use ($profile, $document, $userId): BankImportProfile {
            $created = BankImportProfile::query()->create([
                'code' => $this->freeCode((string) ($profile['code'] ?? 'IMPORTED')),
                'name' => (string) $profile['name'],
                'description' => $profile['description'] ?? null,
                'provider_type' => (string) $profile['provider_type'],
                'file_format' => (string) $profile['file_format'],
                'is_system_preset' => false,
                'is_active' => true,
                'parser_config' => ParserConfig::fromArray((array) $profile['parser_config'])->toArray(),
                'created_by' => $userId,
                'updated_by' => $userId,
            ]);

            foreach ((array) ($document['rules'] ?? []) as $rule) {
                $needsAccount = in_array($rule['action_type'] ?? '', ['direct_gl_posting', 'fx_difference'], true) && ($rule['booking_template']['category'] ?? null) !== 'bank_expense';

                BankRegexRule::query()->create([
                    'bank_import_profile_id' => $created->id,
                    'priority' => (int) ($rule['priority'] ?? 100),
                    'name' => (string) ($rule['name'] ?? 'Rule'),
                    'is_active' => ! $needsAccount && (bool) ($rule['is_active'] ?? true),
                    'stop_on_match' => (bool) ($rule['stop_on_match'] ?? false),
                    'match_field' => (string) ($rule['match_field'] ?? 'any'),
                    'pattern' => (string) ($rule['pattern'] ?? ''),
                    'conditions' => $rule['conditions'] ?? null,
                    'action_type' => (string) ($rule['action_type'] ?? 'extract_invoice_ref'),
                    'extraction_group' => $rule['extraction_group'] ?? null,
                    'booking_template' => $rule['booking_template'] ?? null,
                    'learned_from_count' => 0,
                    'is_learned' => false,
                ]);
            }

            return $created;
        });
    }

    private function editable(string $id): BankImportProfile
    {
        $profile = $this->find($id);

        if ($profile->is_system_preset || $profile->tenant_id === null) {
            throw new ImportRefusedException('system_preset_readonly', [], 403);
        }

        return $profile;
    }

    private function assertCodeFree(string $code): void
    {
        if (BankImportProfile::query()->where('code', $code)->exists()) {
            throw new ImportRefusedException('profile_code_taken', ['code' => $code]);
        }
    }

    private function freeCode(string $base): string
    {
        $code = $base.'_COPY';
        $n = 1;

        while (BankImportProfile::query()->where('code', $code)->exists()) {
            $code = $base.'_COPY'.(++$n);
        }

        return mb_substr($code, 0, 60);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        $attributes = array_intersect_key($data, array_flip(['bank_account_id', 'code', 'name', 'description', 'provider_type', 'file_format', 'is_active']));

        if (isset($data['parser_config'])) {
            $attributes['parser_config'] = ParserConfig::fromArray((array) $data['parser_config'])->toArray();
        }

        return $attributes;
    }
}
