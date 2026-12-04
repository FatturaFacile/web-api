<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains\Support;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use InvalidArgumentException;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use RuntimeException;

/**
 * Writes balanced, posted journal entries of the demo tenant straight into journal_entries / journal_lines and keeps the progressive libro giornale number
 * per fiscal year (gl_journal_number_sequences) in step with the real posting services. One instance is shared by all domain seeders through the context
 * bag (key "ledger"); the last seeder calls finalize() to number the book in the order of the posting dates.
 */
final class DemoLedger
{
    /** @var array<string, string> account code => id */
    private array $accounts = [];

    /** @var list<array{id: string, year_id: string, start: string, end: string}> */
    private array $periods = [];

    private int $entrySeq = 0;

    private int $rows = 0;

    public function __construct(private readonly DemoSeedContext $context) {}

    public static function of(DemoSeedContext $context): self
    {
        $ledger = $context->get('ledger');
        if (! $ledger instanceof self) {
            $ledger = new self($context);
            $context->put('ledger', $ledger);
        }

        return $ledger;
    }

    public function loadAccounts(): void
    {
        $this->accounts = DB::table('chart_of_accounts')
            ->where('tenant_id', $this->context->tenantId())
            ->pluck('id', 'account_code')
            ->map(static fn ($id): string => (string) $id)
            ->all();
    }

    public function registerPeriods(): void
    {
        $this->periods = DB::table('fiscal_periods')
            ->where('tenant_id', $this->context->tenantId())
            ->orderBy('start_date')
            ->get(['id', 'fiscal_year_id', 'start_date', 'end_date'])
            ->map(static fn ($p): array => ['id' => (string) $p->id, 'year_id' => (string) $p->fiscal_year_id, 'start' => (string) $p->start_date, 'end' => (string) $p->end_date])
            ->all();
    }

    public function account(string $code): string
    {
        if ($this->accounts === []) {
            $this->loadAccounts();
        }

        return $this->accounts[$code] ?? throw new RuntimeException("Account {$code} is not part of the chart of accounts of the demo tenant.");
    }

    public function hasAccount(string $code): bool
    {
        if ($this->accounts === []) {
            $this->loadAccounts();
        }

        return isset($this->accounts[$code]);
    }

    /**
     * @return array{id: string, year_id: string}
     */
    public function period(CarbonImmutable|string $date): array
    {
        if ($this->periods === []) {
            $this->registerPeriods();
        }
        $day = $date instanceof CarbonImmutable ? $date->toDateString() : $date;
        foreach ($this->periods as $period) {
            if ($day >= substr($period['start'], 0, 10) && $day <= substr($period['end'], 0, 10)) {
                return ['id' => $period['id'], 'year_id' => $period['year_id']];
            }
        }

        throw new RuntimeException("No fiscal period covers {$day}.");
    }

    /**
     * Posts one balanced entry and returns its id.
     *
     * @param  list<array<string, mixed>>  $lines  account (code), debit, credit, description, partner_type, partner_id, vat_code_id, vat_base, vat_tax, vat_rate, vat_treatment, cost_center_id, project_id
     */
    public function post(
        CarbonImmutable|string $date,
        string $description,
        array $lines,
        ?string $sourceType = null,
        ?string $sourceId = null,
        ?string $documentNumber = null,
        string $journalType = 'standard',
        ?string $entryId = null,
    ): string {
        $day = $date instanceof CarbonImmutable ? $date->toDateString() : $date;
        $period = $this->period($day);

        $debit = 0.0;
        $credit = 0.0;
        foreach ($lines as $line) {
            $debit += (float) ($line['debit'] ?? 0);
            $credit += (float) ($line['credit'] ?? 0);
        }
        if (abs($debit - $credit) > 0.004 || $debit <= 0) {
            throw new InvalidArgumentException(sprintf('Unbalanced demo journal entry "%s": debit %.2f credit %.2f.', $description, $debit, $credit));
        }

        $this->entrySeq++;
        $tenantId = $this->context->tenantId();
        $number = (int) DB::table('journal_entries')->where('tenant_id', $tenantId)->where('fiscal_year_id', $period['year_id'])->max('journal_number') + 1;
        $this->syncSequence($period['year_id'], $number);

        $entryId ??= $this->context->id('journal-entry-'.$this->entrySeq);
        $postedAt = CarbonImmutable::parse($day)->setTime(9, 0)->toDateTimeString();
        $currency = $this->context->currency();

        $entry = [
            'id' => $entryId,
            'tenant_id' => $tenantId,
            'fiscal_period_id' => $period['id'],
            'fiscal_year_id' => $period['year_id'],
            'entry_number' => 'GJ-'.substr($day, 0, 4).'-'.str_pad((string) $number, 6, '0', STR_PAD_LEFT),
            'journal_number' => $number,
            'posting_date' => $day,
            'document_date' => $day,
            'ledger_type' => 'statutory',
            'journal_type' => $journalType,
            'description' => $description,
            'source_document_type' => $sourceType,
            'source_document_id' => $sourceId,
            'document_number' => $documentNumber,
            'status' => 'posted',
            'total_amount' => round($debit, 2),
            'posted_at' => $postedAt,
        ];

        $rows = [];
        foreach (array_values($lines) as $i => $line) {
            $d = round((float) ($line['debit'] ?? 0), 2);
            $c = round((float) ($line['credit'] ?? 0), 2);
            $rows[] = [
                'id' => $this->context->id('journal-line-'.$this->entrySeq.'-'.($i + 1)),
                'tenant_id' => $tenantId,
                'journal_entry_id' => $entryId,
                'posting_date' => $day,
                'line_number' => $i + 1,
                'account_id' => $this->account((string) $line['account']),
                'cost_center_id' => $line['cost_center_id'] ?? null,
                'project_id' => $line['project_id'] ?? null,
                'partner_type' => $line['partner_type'] ?? null,
                'partner_id' => $line['partner_id'] ?? null,
                'description' => mb_substr((string) ($line['description'] ?? $description), 0, 250),
                'debit_amount' => $d,
                'credit_amount' => $c,
                'currency' => $currency,
                'exchange_rate' => 1,
                'amount_in_functional_currency' => $d > 0 ? $d : $c,
                'functional_debit' => $d,
                'functional_credit' => $c,
                'vat_code_id' => $line['vat_code_id'] ?? null,
                'vat_base_amount' => round((float) ($line['vat_base'] ?? 0), 2),
                'vat_tax_amount' => round((float) ($line['vat_tax'] ?? 0), 2),
                'vat_rate_percent' => $line['vat_rate'] ?? null,
                'vat_treatment' => $line['vat_treatment'] ?? null,
            ];
        }

        DemoDb::insert($this->context, 'journal_entries', [$entry]);
        DemoDb::insert($this->context, 'journal_lines', $rows);
        $this->rows += 1 + count($rows);

        return $entryId;
    }

    /**
     * The real posting services (the payroll ledger service, for one) take their numbers from the sequence table: keep it in step.
     */
    private function syncSequence(string $yearId, int $number): void
    {
        $updated = DB::table('gl_journal_number_sequences')
            ->where('tenant_id', $this->context->tenantId())
            ->where('fiscal_year_id', $yearId)
            ->update(['last_number' => $number]);

        if ($updated === 0) {
            DemoDb::insert($this->context, 'gl_journal_number_sequences', [[
                'id' => $this->context->id('journal-sequence-'.$yearId),
                'tenant_id' => $this->context->tenantId(),
                'fiscal_year_id' => $yearId,
                'last_number' => $number,
            ]]);
        }
    }

    /**
     * Gives the libro giornale its final shape: the entries of each fiscal year are numbered progressively in the order of their posting date (the domains
     * post by topic, not by date), then the journal number counters of the years are written. Call once, when the last domain has posted.
     */
    public function finalize(): int
    {
        $tenantId = $this->context->tenantId();
        DB::table('journal_entries')->where('tenant_id', $tenantId)->whereNotNull('journal_number')->update(['journal_number' => DB::raw('-journal_number')]);

        $entries = DB::table('journal_entries')
            ->where('tenant_id', $tenantId)
            ->whereNotNull('fiscal_year_id')
            ->orderBy('fiscal_year_id')
            ->orderBy('posting_date')
            ->orderBy('id')
            ->get(['id', 'fiscal_year_id', 'posting_date', 'entry_number']);

        $last = [];
        foreach ($entries as $entry) {
            $year = (string) $entry->fiscal_year_id;
            $last[$year] = ($last[$year] ?? 0) + 1;
            $update = ['journal_number' => $last[$year]];
            if (str_starts_with((string) $entry->entry_number, 'GJ-')) {
                $update['entry_number'] = 'GJ-'.substr((string) $entry->posting_date, 0, 4).'-'.str_pad((string) $last[$year], 6, '0', STR_PAD_LEFT);
            }
            DB::table('journal_entries')->where('id', $entry->id)->update($update);
        }

        $rows = [];
        foreach ($last as $yearId => $number) {
            $rows[] = [
                'id' => $this->context->id('journal-sequence-'.$yearId),
                'tenant_id' => $tenantId,
                'fiscal_year_id' => $yearId,
                'last_number' => $number,
            ];
        }
        DB::table('gl_journal_number_sequences')->where('tenant_id', $tenantId)->delete();

        return DemoDb::insert($this->context, 'gl_journal_number_sequences', $rows);
    }

    public function rowsWritten(): int
    {
        return $this->rows;
    }
}
