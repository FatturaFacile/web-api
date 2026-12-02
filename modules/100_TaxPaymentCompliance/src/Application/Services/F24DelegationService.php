<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\TaxPaymentCompliance\Domain\Enums\F24ModelType;
use Modules\TaxPaymentCompliance\Domain\Enums\F24Section;
use Modules\TaxPaymentCompliance\Domain\Enums\F24Status;
use Modules\TaxPaymentCompliance\Domain\Enums\TransmissionChannel;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\Services\F24DelegationRules;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Models\F24TaxLine;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;

/**
 * Lifecycle of the ItalianF24TaxDelegation aggregate: draft (editable) -> validated (every rule satisfied) -> exported (PDF and telematic flow stored) ->
 * paid reconciled (quietanza registered). Totals, section subtotals, the net balance and the transmission channel are always recomputed from the lines, and
 * the compensated credits are reserved in the credit drawer for as long as the lines use them.
 */
final readonly class F24DelegationService
{
    public function __construct(
        private F24DelegationRules $rules,
        private TaxReferenceRepository $reference,
        private TaxCreditService $credits,
        private TaxpayerProfileService $profiles,
        private TenantContext $tenantContext,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  status, from, to, channel
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return ItalianF24TaxDelegation::query()
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
            ->when(isset($filters['transmission_channel']), static fn ($query) => $query->where('transmission_channel', $filters['transmission_channel']))
            ->when(isset($filters['from']), static fn ($query) => $query->whereDate('payment_due_date', '>=', $filters['from']))
            ->when(isset($filters['to']), static fn ($query) => $query->whereDate('payment_due_date', '<=', $filters['to']))
            ->orderByDesc('payment_due_date')->orderByDesc('reference')
            ->paginate($perPage);
    }

    public function find(string $id): ItalianF24TaxDelegation
    {
        return ItalianF24TaxDelegation::query()->with('lines')->find($id) ?? throw TaxPaymentRuleViolation::because('F24_NOT_FOUND', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data  header fields and `lines`
     */
    public function create(array $data, ?string $userId, array $compileSources = []): ItalianF24TaxDelegation
    {
        $profile = $this->profiles->current();
        $fiscalCode = (string) ($data['taxpayer_fiscal_code'] ?? $profile->fiscal_code ?? '');

        if ($fiscalCode === '') {
            throw TaxPaymentRuleViolation::because('PROFILE_MISSING');
        }

        return DB::transaction(function () use ($data, $userId, $profile, $fiscalCode, $compileSources): ItalianF24TaxDelegation {
            $f24 = new ItalianF24TaxDelegation([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'reference' => $this->nextReference((string) $data['payment_due_date']),
                'model_type' => $data['model_type'] ?? F24ModelType::Ordinario->value,
                'payment_due_date' => $data['payment_due_date'],
                'taxpayer_fiscal_code' => strtoupper($fiscalCode),
                'vat_number' => $data['vat_number'] ?? $profile->vat_number,
                'taxpayer_name' => $data['taxpayer_name'] ?? $profile->taxpayer_name,
                'bank_account_id' => $data['bank_account_id'] ?? null,
                'status' => F24Status::Draft,
                'compile_sources' => $compileSources === [] ? null : $compileSources,
                'created_by' => $userId,
                'transmission_channel' => TransmissionChannel::CbiHomeBanking,
            ]);
            $f24->save();

            return $this->replaceLines($f24, (array) ($data['lines'] ?? []), isset($data['transmission_channel']) ? TransmissionChannel::from((string) $data['transmission_channel']) : null);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): ItalianF24TaxDelegation
    {
        $f24 = $this->editable($id);

        return DB::transaction(function () use ($f24, $data): ItalianF24TaxDelegation {
            $f24->update(array_filter([
                'model_type' => $data['model_type'] ?? null,
                'payment_due_date' => $data['payment_due_date'] ?? null,
                'taxpayer_fiscal_code' => isset($data['taxpayer_fiscal_code']) ? strtoupper((string) $data['taxpayer_fiscal_code']) : null,
                'vat_number' => $data['vat_number'] ?? null,
                'taxpayer_name' => $data['taxpayer_name'] ?? null,
                'bank_account_id' => $data['bank_account_id'] ?? null,
                'status' => F24Status::Draft,
            ], static fn (mixed $value): bool => $value !== null));

            $channel = isset($data['transmission_channel']) ? TransmissionChannel::from((string) $data['transmission_channel']) : null;

            return $this->replaceLines($f24, array_key_exists('lines', $data) ? (array) $data['lines'] : $this->lineArrays($f24), $channel);
        });
    }

    public function delete(string $id): void
    {
        $f24 = $this->editable($id);

        DB::transaction(function () use ($f24): void {
            $this->credits->release($this->lineArrays($f24));
            $f24->lines()->delete();
            $f24->delete();
        });
    }

    /**
     * Runs every check; a clean delegation becomes `validated`, otherwise it goes back to draft.
     *
     * @return array{f24: ItalianF24TaxDelegation, issues: list<array{path: string, code: string, params: array<string, string|int>}>}
     */
    public function validate(string $id): array
    {
        $f24 = $this->find($id);

        if ($f24->status === F24Status::Exported || $f24->status === F24Status::PaidReconciled) {
            return ['f24' => $f24, 'issues' => []];
        }

        $issues = $this->issues($f24);

        if ($f24->taxpayer_fiscal_code === '') {
            $issues[] = ['path' => 'taxpayer_fiscal_code', 'code' => 'F24_PROFILE_FISCAL_CODE', 'params' => []];
        }

        $f24->update(['status' => $issues === [] ? F24Status::Validated : F24Status::Draft]);

        return ['f24' => $f24->refresh()->load('lines'), 'issues' => $issues];
    }

    /**
     * @return list<array{path: string, code: string, params: array<string, string|int>}>
     */
    public function issues(ItalianF24TaxDelegation $f24): array
    {
        return $this->rules->validate(
            $f24->model_type,
            $this->ruleLines($f24),
            $this->reference->catalog(),
            $f24->transmission_channel,
            Cents::from($this->profiles->current()->overdue_tax_rolls_amount),
        );
    }

    /**
     * Snapshot of the delegation for the exporters, in cents.
     *
     * @return array{reference: string, taxpayer_fiscal_code: string, vat_number: string|null, taxpayer_name: string|null, payment_due_date: string, total_debit: int, total_credit: int, lines: list<array<string, mixed>>}
     */
    public function snapshot(ItalianF24TaxDelegation $f24): array
    {
        $lines = [];

        foreach ($f24->lines as $line) {
            $lines[] = [
                'section' => $line->section,
                'tax_code' => $line->tax_code,
                'entity_code' => $line->entity_code,
                'installment' => $line->installment,
                'reference_number' => $line->reference_number,
                'year' => $line->reference_year,
                'debit_cents' => Cents::from($line->debit_amount),
                'credit_cents' => Cents::from($line->credit_amount),
            ];
        }

        $order = array_flip(F24Section::values());
        usort($lines, static fn (array $a, array $b): int => ($order[$a['section']] ?? 9) <=> ($order[$b['section']] ?? 9));

        return [
            'reference' => (string) $f24->reference,
            'taxpayer_fiscal_code' => (string) $f24->taxpayer_fiscal_code,
            'vat_number' => $f24->vat_number,
            'taxpayer_name' => $f24->taxpayer_name,
            'payment_due_date' => $f24->payment_due_date->toDateString(),
            'total_debit' => Cents::from($f24->total_debit),
            'total_credit' => Cents::from($f24->total_credit_offset),
            'lines' => $lines,
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    public function replaceLines(ItalianF24TaxDelegation $f24, array $lines, ?TransmissionChannel $requested = null): ItalianF24TaxDelegation
    {
        $this->credits->release($this->lineArrays($f24));
        $f24->lines()->forceDelete();

        $normalized = [];

        foreach ($lines as $index => $line) {
            $normalized[] = [
                'section' => (string) $line['section'],
                'tax_code' => (string) $line['tax_code'],
                'entity_code' => $line['entity_code'] ?? null,
                'installment' => $line['installment'] ?? null,
                'reference_number' => $line['reference_number'] ?? null,
                'reference_year' => isset($line['reference_year']) ? (string) $line['reference_year'] : null,
                'debit_amount' => Cents::format(Cents::from($line['debit_amount'] ?? 0)),
                'credit_amount' => Cents::format(Cents::from($line['credit_amount'] ?? 0)),
                'source' => $line['source'] ?? 'manual',
                'source_id' => $line['source_id'] ?? null,
                'tax_credit_id' => $line['tax_credit_id'] ?? null,
                'ravvedimento_reference_id' => $line['ravvedimento_reference_id'] ?? null,
                'position' => $index,
            ];
        }

        $this->credits->reserve($normalized);

        foreach ($normalized as $line) {
            F24TaxLine::create($line + ['tenant_id' => $f24->tenant_id, 'f24_id' => $f24->id]);
        }

        $f24->load('lines');
        $ruleLines = $this->ruleLines($f24);
        $totals = $this->rules->totals($ruleLines);
        $sections = [];

        foreach ($this->rules->subtotals($ruleLines) as $section => $subtotal) {
            $sections[$section] = ['debit' => Cents::format($subtotal['debit']), 'credit' => Cents::format($subtotal['credit'])];
        }

        $f24->update([
            'sections' => array_keys($sections),
            'section_subtotals' => $sections,
            'total_debit' => Cents::format($totals['debit']),
            'total_credit_offset' => Cents::format($totals['credit']),
            'final_net_balance' => Cents::format($totals['net']),
            'transmission_channel' => $this->rules->resolveChannel($ruleLines, $requested ?? $f24->transmission_channel),
        ]);

        return $f24->refresh()->load('lines');
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function lineArrays(ItalianF24TaxDelegation $f24): array
    {
        return $f24->lines->map(static fn (F24TaxLine $line): array => $line->only(['section', 'tax_code', 'tax_credit_id', 'credit_amount', 'debit_amount']))->values()->all();
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function ruleLines(ItalianF24TaxDelegation $f24): array
    {
        return $f24->lines->map(static fn (F24TaxLine $line): array => [
            'section' => $line->section,
            'tax_code' => $line->tax_code,
            'entity_code' => $line->entity_code,
            'installment' => $line->installment,
            'reference_number' => $line->reference_number,
            'year' => $line->reference_year,
            'debit' => $line->debit_amount,
            'credit' => $line->credit_amount,
        ])->values()->all();
    }

    private function editable(string $id): ItalianF24TaxDelegation
    {
        $f24 = $this->find($id);

        if (! $f24->status->isEditable()) {
            throw TaxPaymentRuleViolation::because('F24_NOT_EDITABLE', ['status' => $f24->status->value], 409);
        }

        return $f24;
    }

    private function nextReference(string $dueDate): string
    {
        $year = (int) substr($dueDate, 0, 4);
        $count = ItalianF24TaxDelegation::withTrashed()->where('reference', 'like', 'F24-'.$year.'-%')->count();

        return sprintf('F24-%d-%04d', $year, $count + 1);
    }
}
