<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Modules\UniversalBankStatementImporter\Domain\Enums\AmountMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;

/**
 * Shared validation building blocks: references stay inside the active company, and the reader settings of a profile.
 */
trait BankImportRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at');
    }

    /** A profile of the company or a system preset. */
    protected function profileRef(): Exists
    {
        $tenantId = $this->tenantId();

        return Rule::exists('bank_import_profiles', 'id')->where(static fn ($query) => $query->whereNull('deleted_at')->where(static fn ($q) => $q->whereNull('tenant_id')->orWhere('tenant_id', $tenantId)));
    }

    protected function ledgerAccount(): Exists
    {
        return Rule::exists('chart_of_accounts', 'id')->where('tenant_id', $this->tenantId());
    }

    /**
     * Rules of the `parser_config` object under the given key (profiles) or at the root of an inline override.
     *
     * @return array<string, mixed>
     */
    protected function parserConfigRules(string $prefix): array
    {
        $key = static fn (string $field): string => $prefix === '' ? $field : $prefix.'.'.$field;

        return [
            $key('encoding') => ['nullable', Rule::in(ParserConfig::ENCODINGS)],
            $key('delimiter') => ['nullable', Rule::in(ParserConfig::DELIMITERS)],
            $key('enclosure') => ['nullable', 'string', 'max:1'],
            $key('escape') => ['nullable', 'string', 'max:1'],
            $key('header_row_index') => ['nullable', 'integer', 'min:-1', 'max:200'],
            $key('skip_footer_rows') => ['nullable', 'integer', 'min:0', 'max:200'],
            $key('date_format') => ['nullable', 'string', 'max:40'],
            $key('decimal_separator') => ['nullable', 'string', 'max:5'],
            $key('thousands_separator') => ['nullable', 'string', 'max:5'],
            $key('amount_mode') => ['nullable', Rule::enum(AmountMode::class)],
            $key('column_mappings') => ['nullable', 'array'],
            $key('column_mappings.*') => ['nullable'],
            $key('sign_values') => ['nullable', 'array'],
            $key('sign_values.credit') => ['nullable', 'array'],
            $key('sign_values.debit') => ['nullable', 'array'],
            $key('fee_mode') => ['nullable', Rule::in(['net_in_amount', 'gross_in_amount'])],
            $key('invert_sign') => ['nullable', 'boolean'],
            $key('currency') => ['nullable', 'string', 'size:3'],
            $key('opening_balance_cell') => ['nullable', 'string', 'max:10', 'regex:/^[A-Za-z]{1,3}\d{1,6}$/'],
            $key('closing_balance_cell') => ['nullable', 'string', 'max:10', 'regex:/^[A-Za-z]{1,3}\d{1,6}$/'],
            $key('sheet_index') => ['nullable', 'integer', 'min:0', 'max:50'],
            $key('skip_row_pattern') => ['nullable', 'string', 'max:500'],
        ];
    }

    /**
     * @return list<string>
     */
    protected function formatValues(): array
    {
        return FileFormat::values();
    }

    /**
     * Decodes the fields a multipart request carries as JSON text.
     *
     * @param  list<string>  $fields
     */
    protected function decodeJsonFields(array $fields): void
    {
        $decoded = [];

        foreach ($fields as $field) {
            $value = $this->input($field);

            if (is_string($value) && $value !== '') {
                $decoded[$field] = json_decode($value, true);
            }
        }

        if ($decoded !== []) {
            $this->merge($decoded);
        }
    }
}
