<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Arr;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Enums\CreditFacilityType;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Models\BankCreditLine;

/**
 * Bank credit lines (castelletto): maintenance, and the real-time utilisation. Utilisation is the advance drawn on the bank: it grows when a batch is
 * presented and falls when its items settle or come back unpaid. `available_amount` is kept equal to granted minus utilised.
 */
final class CreditLineService
{
    private const array FIELDS = [
        'company_bank_account_id', 'facility_type', 'granted_limit_amount', 'interest_rate_percentage', 'commission_fee_amount', 'advance_percentage', 'currency',
        'valid_from', 'valid_to', 'is_active',
    ];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $filters  bank_account_id, facility_type, active
     * @return LengthAwarePaginator<int, BankCreditLine>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = BankCreditLine::query()->orderBy('facility_type');

        if (! empty($filters['bank_account_id'])) {
            $query->where('company_bank_account_id', (string) $filters['bank_account_id']);
        }

        if (! empty($filters['facility_type'])) {
            $query->where('facility_type', (string) $filters['facility_type']);
        }

        if (isset($filters['active'])) {
            $query->where('is_active', filter_var($filters['active'], FILTER_VALIDATE_BOOLEAN));
        }

        return $query->paginate($perPage);
    }

    public function find(string $id): BankCreditLine
    {
        return BankCreditLine::query()->find($id) ?? throw CollectionException::because('credit_line_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): BankCreditLine
    {
        $payload = Arr::only($data, self::FIELDS);
        $granted = (string) $payload['granted_limit_amount'];

        return BankCreditLine::query()->create($payload + [
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'company_id' => (string) $this->tenantContext->getTenantId(),
            'utilized_amount' => '0.00',
            'available_amount' => Calc::halfUp($granted),
            'created_by' => $userId,
        ])->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): BankCreditLine
    {
        $line = $this->find($id);
        $payload = Arr::only($data, self::FIELDS);

        if (isset($payload['granted_limit_amount']) && Calc::compare((string) $payload['granted_limit_amount'], (string) $line->utilized_amount) < 0) {
            throw CollectionException::because('limit_below_utilization');
        }

        $line->fill($payload + ['updated_by' => $userId]);
        $line->available_amount = Calc::sub((string) $line->granted_limit_amount, (string) $line->utilized_amount);
        $line->save();

        return $line->refresh();
    }

    /**
     * The facility a batch draws on.
     */
    public function facilityFor(BatchType $type, AccountingMode $mode): ?CreditFacilityType
    {
        return match ($mode) {
            AccountingMode::AFTER_COLLECTION => null,
            AccountingMode::PRO_SOLUTO => CreditFacilityType::FACTORING_PRO_SOLUTO,
            AccountingMode::PRO_SOLVENDO => CreditFacilityType::FACTORING_PRO_SOLVENDO,
            AccountingMode::SUBJECT_TO_COLLECTION => $type === BatchType::INVOICE_ADVANCE_SBF ? CreditFacilityType::INVOICE_ADVANCE : CreditFacilityType::SBF_RIBA,
        };
    }

    /**
     * The active line of a bank for a facility, valid on the date and in the currency.
     */
    public function lineFor(string $bankAccountId, CreditFacilityType $facility, string $date, string $currency, ?string $lineId = null): BankCreditLine
    {
        $query = BankCreditLine::query()
            ->where('company_bank_account_id', $bankAccountId)
            ->where('facility_type', $facility->value)
            ->where('currency', $currency)
            ->where('is_active', true);

        if ($lineId !== null) {
            $query->whereKey($lineId);
        }

        $line = $query->get()->first(static fn (BankCreditLine $candidate): bool => $candidate->isValidOn($date));

        return $line ?? throw CollectionException::because('credit_line_missing', ['facility' => $facility->value]);
    }

    /**
     * Draws the amount on the line (inside the caller's transaction); refused above the granted limit.
     */
    public function reserve(string $lineId, string $amount): BankCreditLine
    {
        $line = BankCreditLine::query()->lockForUpdate()->findOrFail($lineId);
        $utilized = Calc::add((string) $line->utilized_amount, $amount);

        if (Calc::compare($utilized, (string) $line->granted_limit_amount) > 0) {
            throw CollectionException::because('credit_line_exceeded', [
                'available' => (string) $line->available_amount,
                'requested' => $amount,
            ]);
        }

        $line->utilized_amount = $utilized;
        $line->available_amount = Calc::sub((string) $line->granted_limit_amount, $utilized);
        $line->save();

        return $line;
    }

    /**
     * Gives the amount back to the line (settlement or unpaid), never below zero.
     */
    public function release(string $lineId, string $amount): BankCreditLine
    {
        $line = BankCreditLine::query()->lockForUpdate()->findOrFail($lineId);
        $utilized = Calc::sub((string) $line->utilized_amount, $amount);

        if (Calc::compare($utilized, '0.00') < 0) {
            $utilized = '0.00';
        }

        $line->utilized_amount = $utilized;
        $line->available_amount = Calc::sub((string) $line->granted_limit_amount, $utilized);
        $line->save();

        return $line;
    }
}
