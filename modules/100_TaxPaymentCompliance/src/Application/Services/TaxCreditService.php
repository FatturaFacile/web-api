<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Models\TaxCredit;

/**
 * Drawer of the tax credits available for horizontal offset (cassetto crediti tributari): accrued, used and residual amount by tax code and year. A credit is
 * reserved by the F24 lines that use it (`used_amount`) and released again when those lines change or the delegation is deleted.
 */
final readonly class TaxCreditService
{
    public function __construct(private TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $filters  tax_code, credit_year, only_available
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return $this->query($filters)->orderByDesc('credit_year')->orderBy('tax_code')->paginate($perPage);
    }

    /**
     * Credits with a residual balance, oldest first, grouped for the drawer.
     *
     * @return array{credits: Collection<int, TaxCredit>, totals: array{original: string, used: string, residual: string}}
     */
    public function drawer(?CarbonImmutable $on = null): array
    {
        $today = ($on ?? CarbonImmutable::today())->toDateString();
        $credits = TaxCredit::query()
            ->where(static fn ($query) => $query->whereNull('available_from')->orWhere('available_from', '<=', $today))
            ->where(static fn ($query) => $query->whereNull('expires_on')->orWhere('expires_on', '>=', $today))
            ->orderBy('credit_year')->orderBy('tax_code')->get();

        $original = $credits->sum(static fn (TaxCredit $credit): int => Cents::from($credit->original_amount));
        $used = $credits->sum(static fn (TaxCredit $credit): int => Cents::from($credit->used_amount));

        return [
            'credits' => $credits,
            'totals' => ['original' => Cents::format($original), 'used' => Cents::format($used), 'residual' => Cents::format($original - $used)],
        ];
    }

    public function find(string $id): TaxCredit
    {
        return TaxCredit::query()->find($id) ?? throw TaxPaymentRuleViolation::because('CREDIT_NOT_FOUND', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): TaxCredit
    {
        return TaxCredit::create($data + ['tenant_id' => (string) $this->tenantContext->getTenantId(), 'used_amount' => 0, 'created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): TaxCredit
    {
        $credit = $this->find($id);

        if (isset($data['original_amount']) && Cents::from($data['original_amount']) < Cents::from($credit->used_amount)) {
            throw TaxPaymentRuleViolation::because('CREDIT_INSUFFICIENT', ['requested' => Cents::format(Cents::from($credit->used_amount)), 'available' => Cents::format(Cents::from($data['original_amount']))]);
        }

        $credit->update($data);

        return $credit->refresh();
    }

    public function delete(string $id): void
    {
        $credit = $this->find($id);

        if (Cents::from($credit->used_amount) > 0) {
            throw TaxPaymentRuleViolation::because('CREDIT_IN_USE');
        }

        $credit->delete();
    }

    /**
     * Reserves the credit amounts of the lines (`tax_credit_id` and `credit_amount`).
     *
     * @param  list<array<string, mixed>>  $lines
     */
    public function reserve(array $lines): void
    {
        foreach ($this->usage($lines) as $creditId => $cents) {
            $credit = $this->find($creditId);
            $available = Cents::from($credit->original_amount) - Cents::from($credit->used_amount);

            if ($cents > $available) {
                throw TaxPaymentRuleViolation::because('CREDIT_INSUFFICIENT', ['requested' => Cents::format($cents), 'available' => Cents::format($available)]);
            }

            $credit->update(['used_amount' => Cents::format(Cents::from($credit->used_amount) + $cents)]);
        }
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    public function release(array $lines): void
    {
        foreach ($this->usage($lines) as $creditId => $cents) {
            $credit = TaxCredit::query()->find($creditId);

            if ($credit !== null) {
                $credit->update(['used_amount' => Cents::format(max(0, Cents::from($credit->used_amount) - $cents))]);
            }
        }
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     * @return array<string, int> credit id => cents
     */
    private function usage(array $lines): array
    {
        $usage = [];

        foreach ($lines as $line) {
            $creditId = $line['tax_credit_id'] ?? null;
            $cents = Cents::from($line['credit_amount'] ?? 0);

            if ($creditId !== null && $cents > 0) {
                $usage[(string) $creditId] = ($usage[(string) $creditId] ?? 0) + $cents;
            }
        }

        return $usage;
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<TaxCredit>
     */
    private function query(array $filters)
    {
        return TaxCredit::query()
            ->when(isset($filters['tax_code']), static fn ($query) => $query->where('tax_code', $filters['tax_code']))
            ->when(isset($filters['credit_year']), static fn ($query) => $query->where('credit_year', $filters['credit_year']))
            ->when(! empty($filters['only_available']), static fn ($query) => $query->whereColumn('used_amount', '<', 'original_amount'));
    }
}
