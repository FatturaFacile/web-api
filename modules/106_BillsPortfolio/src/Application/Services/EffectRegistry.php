<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\BillsPortfolio\Domain\Enums\EffectDirection;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Models\EffectAllocation;
use Modules\BillsPortfolio\Models\EffectAttachment;
use Modules\BillsPortfolio\Models\PortfolioEffect;

/**
 * The vault (cassaforte titoli): registration of the instruments against the open invoices or the supplier items, with the stamp duty check, the
 * Prima Nota of the receipt and the scans of the physical instrument.
 */
final class EffectRegistry
{
    private const array EDITABLE = [
        'payment_place', 'domicile_bank_name', 'abi', 'cab', 'iban', 'swiss_iid', 'bic', 'drawer_name', 'drawee_name', 'payee_name', 'value_days', 'notes', 'bank_account_id',
    ];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly StampRuleService $stamps,
        private readonly ScheduleCoverage $coverage,
        private readonly PortfolioPostingPlanner $planner,
        private readonly PortfolioLedgerPoster $poster,
        private readonly LifecycleRecorder $recorder,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  status (comma list), effect_type, direction, customer_id, supplier_id, due_from, due_to, q, stamp_status, bank_account_id
     * @return LengthAwarePaginator<int, PortfolioEffect>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = PortfolioEffect::query()->with(['customer', 'supplier', 'endorsedTo'])->withCount('attachments')->orderBy('due_date')->orderBy('protocol_number');

        if (! empty($filters['status'])) {
            $query->whereIn('status', array_filter(array_map('trim', explode(',', (string) $filters['status']))));
        }

        foreach (['effect_type', 'direction', 'customer_id', 'supplier_id', 'bank_account_id'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        if (! empty($filters['stamp_status'])) {
            $query->where('stamp_duty_status', (string) $filters['stamp_status']);
        }

        if (! empty($filters['due_from'])) {
            $query->whereDate('due_date', '>=', (string) $filters['due_from']);
        }

        if (! empty($filters['due_to'])) {
            $query->whereDate('due_date', '<=', (string) $filters['due_to']);
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(effect_number) LIKE ?', [$term])->orWhereRaw('LOWER(protocol_number) LIKE ?', [$term])->orWhereRaw('LOWER(drawee_name) LIKE ?', [$term]));
        }

        return $query->paginate($perPage);
    }

    public function find(string $id): PortfolioEffect
    {
        return PortfolioEffect::query()
            ->with(['customer', 'supplier', 'endorsedTo', 'bankAccount', 'currentList', 'renewedFrom', 'renewals', 'allocations.installment', 'attachments', 'events', 'dossiers'])
            ->find($id) ?? throw PortfolioException::because('effect_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function register(array $data, ?string $userId): PortfolioEffect
    {
        return DB::transaction(function () use ($data, $userId): PortfolioEffect {
            $type = EffectType::from((string) $data['effect_type']);
            $direction = $type->direction();
            $amount = Money::norm($data['amount']);
            $this->guardParties($type, $data);
            $this->guardDuplicate($type, (string) $data['effect_number']);

            $received = (string) ($data['received_on'] ?? now()->toDateString());
            $stamp = $this->stamps->assess($type, $amount, $data['stamp_duty_declared'] ?? null, (string) $data['issue_date']);
            $tenantId = (string) $this->tenantContext->getTenantId();

            $effect = PortfolioEffect::query()->create([
                'tenant_id' => $tenantId,
                'company_id' => $tenantId,
                'protocol_number' => $this->nextProtocol((string) $data['issue_date']),
                'effect_type' => $type->value,
                'direction' => $direction->value,
                'status' => EffectStatus::IN_PORTAFOGLIO->value,
                'effect_number' => (string) $data['effect_number'],
                'issue_date' => $data['issue_date'],
                'due_date' => $data['due_date'],
                'amount' => $amount,
                'currency' => (string) ($data['currency'] ?? 'EUR'),
                'customer_id' => $direction === EffectDirection::ATTIVO ? $data['customer_id'] : null,
                'supplier_id' => $direction === EffectDirection::PASSIVO ? $data['supplier_id'] : null,
                'stamp_rate_per_mille' => $stamp['rate_per_mille'],
                'stamp_duty_expected' => $stamp['expected'],
                'stamp_duty_declared' => $stamp['declared'],
                'stamp_duty_status' => $stamp['status'],
                'value_days' => (int) ($data['value_days'] ?? 0),
                'created_by' => $userId,
            ] + Arr::only($data, ['payment_place', 'domicile_bank_name', 'abi', 'cab', 'iban', 'swiss_iid', 'bic', 'drawer_name', 'drawee_name', 'payee_name', 'bank_account_id', 'notes']));

            $rows = (array) ($data['allocations'] ?? []);

            if ($direction === EffectDirection::ATTIVO) {
                $this->coverage->cover($effect, array_values($rows));
            } else {
                $this->coverage->settlePayables($effect, (string) $data['supplier_id'], EffectAllocation::COVERS_PAYABLE, array_values($rows), $received, $userId);
            }

            $entry = $this->poster->post($this->planner->registration($effect, $received), $userId);
            $effect->registration_journal_entry_id = (string) $entry->id;
            $effect->save();

            $this->recorder->record($effect, 'REGISTERED', null, EffectStatus::IN_PORTAFOGLIO, $userId, [
                'amount' => $amount,
                'journal_entry_id' => (string) $entry->id,
                'occurred_at' => $received,
                'financials' => ['stamp_duty_expected' => $stamp['expected'], 'stamp_duty_declared' => $stamp['declared'], 'stamp_duty_status' => $stamp['status']],
            ]);

            return $this->find((string) $effect->id);
        });
    }

    /**
     * Details that do not change the accounting. The stamp duty declared can be corrected until the effect leaves the vault.
     *
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): PortfolioEffect
    {
        return DB::transaction(function () use ($id, $data, $userId): PortfolioEffect {
            $effect = PortfolioEffect::query()->whereKey($id)->lockForUpdate()->first() ?? throw PortfolioException::because('effect_not_found', [], 404);

            if ($effect->status !== EffectStatus::IN_PORTAFOGLIO) {
                throw PortfolioException::because('effect_not_editable', ['status' => $effect->status->value]);
            }

            $effect->fill(Arr::only($data, self::EDITABLE) + ['updated_by' => $userId]);

            if (array_key_exists('stamp_duty_declared', $data)) {
                $stamp = $this->stamps->assess($effect->effect_type, (string) $effect->amount, $data['stamp_duty_declared'], $effect->issue_date->toDateString());
                $effect->fill(['stamp_duty_declared' => $stamp['declared'], 'stamp_duty_expected' => $stamp['expected'], 'stamp_duty_status' => $stamp['status'], 'stamp_rate_per_mille' => $stamp['rate_per_mille']]);
            }

            $effect->save();

            return $this->find($id);
        });
    }

    /**
     * Front or back scan of the instrument; a new scan replaces the previous one of the same side.
     */
    public function attach(string $id, string $side, UploadedFile $file, ?string $userId): EffectAttachment
    {
        $effect = $this->find($id);
        $tenantId = (string) $effect->tenant_id;
        $path = Storage::disk('local')->putFileAs('bills-portfolio/'.$tenantId.'/'.$effect->id, $file, Str::uuid7().'.'.($file->getClientOriginalExtension() ?: 'bin'));

        return DB::transaction(function () use ($effect, $side, $file, $userId, $path, $tenantId): EffectAttachment {
            foreach (EffectAttachment::query()->where('portfolio_effect_id', $effect->id)->where('side', $side)->get() as $previous) {
                Storage::disk('local')->delete($previous->storage_path);
                $previous->delete();
            }

            return EffectAttachment::query()->create([
                'tenant_id' => $tenantId,
                'company_id' => $tenantId,
                'portfolio_effect_id' => $effect->id,
                'side' => $side,
                'storage_path' => (string) $path,
                'original_name' => mb_substr($file->getClientOriginalName(), 0, 190),
                'mime_type' => (string) ($file->getClientMimeType() ?: 'application/octet-stream'),
                'size_bytes' => (int) $file->getSize(),
                'sha256' => (string) hash_file('sha256', $file->getRealPath()),
                'created_by' => $userId,
            ]);
        });
    }

    public function attachment(string $effectId, string $attachmentId): EffectAttachment
    {
        return EffectAttachment::query()->where('portfolio_effect_id', $effectId)->find($attachmentId) ?? throw PortfolioException::because('attachment_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function guardParties(EffectType $type, array $data): void
    {
        if ($type->direction() === EffectDirection::ATTIVO) {
            $this->assertContact((string) ($data['customer_id'] ?? ''), ['customer', 'client', 'both'], 'customer_required');

            return;
        }

        $this->assertContact((string) ($data['supplier_id'] ?? ''), ['supplier', 'both'], 'supplier_required');
    }

    /**
     * @param  list<string>  $types
     */
    private function assertContact(string $id, array $types, string $code): void
    {
        $contact = $id === '' ? null : Contact::query()->find($id);
        $type = $contact === null ? null : (is_object($contact->type) ? $contact->type->value : (string) $contact->type);

        if ($contact === null || ! in_array($type, $types, true)) {
            throw PortfolioException::because($code);
        }
    }

    private function guardDuplicate(EffectType $type, string $number): void
    {
        $exists = PortfolioEffect::query()->where('effect_type', $type->value)->where('effect_number', $number)->exists();

        if ($exists) {
            throw PortfolioException::because('duplicate_effect_number', ['number' => $number]);
        }
    }

    private function nextProtocol(string $issueDate): string
    {
        $year = substr($issueDate, 0, 4);
        $count = PortfolioEffect::query()->withTrashed()->where('protocol_number', 'like', "EF-{$year}-%")->count();

        return sprintf('EF-%s-%06d', $year, $count + 1);
    }
}
