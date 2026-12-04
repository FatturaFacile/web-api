<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;
use Modules\GeneralLedger\Services\Tax\TenantAccountingCurrency;
use Modules\GrantsInnovation\Models\DeferredIncomeSchedule;
use Modules\GrantsInnovation\Models\F24CreditCeiling;
use Modules\GrantsInnovation\Models\Transition50Dossier;

/**
 * Double entries of the subsidised asset (OIC 16):
 *  - recognition of the tax credit: Dr "Crediti tributari" / Cr "Contributi in conto impianti, risconti passivi", once per dossier;
 *  - release of the grant to the profit and loss account in proportion to the depreciation of a year: Dr risconti passivi / Cr "Contributi in conto impianti";
 *  - compensation of a quota in the F24 form: Dr "Debiti vs Erario per F24" / Cr "Crediti tributari".
 * Every entry is posted once for its source: posting again returns the entry already in the ledger.
 */
final readonly class GrantsLedgerPoster
{
    public const string TAX_CREDITS_CODE = '1480';

    public const string F24_PAYABLE_CODE = '2259';

    public const string DEFERRED_GRANT_CODE = '2385';

    public const string GRANT_INCOME_CODE = '4385';

    public const string SOURCE_RECOGNITION = 'grants_credit_recognition';

    public const string SOURCE_DEFERRED = 'grants_deferred_release';

    public const string SOURCE_F24 = 'grants_f24_compensation';

    public function __construct(
        private DoubleEntryPostingServiceInterface $posting,
        private FiscalPeriodResolver $periods,
        private TenantContext $tenantContext,
    ) {}

    public function postRecognition(Transition50Dossier $dossier, ?string $actorId = null): ?JournalEntry
    {
        $amount = round((float) $dossier->calculated_tax_credit_amount, 2);

        if ($amount <= 0) {
            return null;
        }

        $date = ($dossier->interconnection_date ?? CarbonImmutable::today())->toDateString();

        return $this->once(self::SOURCE_RECOGNITION, (string) $dossier->id, fn (): JournalEntry => $this->post(
            self::SOURCE_RECOGNITION, (string) $dossier->id, $date, 'GRC-'.substr((string) $dossier->id, 0, 8), 'Tax credit recognised on the subsidised asset (OIC 16)', [
                [$this->account(self::TAX_CREDITS_CODE, 'Crediti tributari (Tax Credits)', 'asset', 'debit'), $amount, 0.0],
                [$this->account(self::DEFERRED_GRANT_CODE, 'Contributi in conto impianti, risconti passivi (Deferred Grants OIC 16)', 'liability', 'credit'), 0.0, $amount],
            ], $actorId,
        ));
    }

    public function postDeferredRelease(DeferredIncomeSchedule $schedule, ?string $actorId = null): ?JournalEntry
    {
        $amount = round((float) $schedule->grant_revenue_recognized_amount, 2);

        if ($amount <= 0) {
            return null;
        }

        $date = sprintf('%04d-12-31', (int) $schedule->fiscal_year);

        return $this->once(self::SOURCE_DEFERRED, (string) $schedule->id, fn (): JournalEntry => $this->post(
            self::SOURCE_DEFERRED, (string) $schedule->id, $date, 'GRD-'.substr((string) $schedule->id, 0, 8), 'Grant released to profit and loss for the depreciation of the year (OIC 16)', [
                [$this->account(self::DEFERRED_GRANT_CODE, 'Contributi in conto impianti, risconti passivi (Deferred Grants OIC 16)', 'liability', 'credit'), $amount, 0.0],
                [$this->account(self::GRANT_INCOME_CODE, 'Contributi in conto impianti (Grant Income)', 'revenue', 'credit'), 0.0, $amount],
            ], $actorId,
        ));
    }

    /**
     * One entry per compensation (the same quota can be compensated in several times).
     */
    public function postF24Compensation(F24CreditCeiling $quota, float $amount, ?string $actorId = null): JournalEntry
    {
        $amount = round($amount, 2);
        $date = CarbonImmutable::today()->toDateString();

        return $this->post(
            self::SOURCE_F24, (string) $quota->id, $date, 'GRF-'.strtoupper(Str::random(10)), 'F24 compensation of the grant tax credit (code '.$quota->tax_code.', quota '.$quota->installment_number.')', [
                [$this->account(self::F24_PAYABLE_CODE, 'Debiti vs Erario per F24 (F24 Payables)', 'liability', 'credit'), $amount, 0.0],
                [$this->account(self::TAX_CREDITS_CODE, 'Crediti tributari (Tax Credits)', 'asset', 'debit'), 0.0, $amount],
            ], $actorId,
        );
    }

    /**
     * @param  callable(): JournalEntry  $poster
     */
    private function once(string $sourceType, string $sourceId, callable $poster): JournalEntry
    {
        return JournalEntry::withoutGlobalScopes()->where('tenant_id', (string) $this->tenantContext->getTenantId())
            ->where('source_document_type', $sourceType)->where('source_document_id', $sourceId)->first() ?? $poster();
    }

    /**
     * @param  list<array{0: ChartOfAccount, 1: float, 2: float}>  $lines
     */
    private function post(string $sourceType, string $sourceId, string $date, string $number, string $description, array $lines, ?string $actorId): JournalEntry
    {
        $tenantId = (string) $this->tenantContext->getTenantId();

        return $this->posting->createAndPost([
            'tenant_id' => $tenantId,
            'company_id' => $tenantId,
            'fiscal_period_id' => $this->periods->forDate($tenantId, $date)->id,
            'posting_date' => $date,
            'document_date' => $date,
            'entry_number' => $number,
            'source_document_type' => $sourceType,
            'source_document_id' => $sourceId,
            'journal_type' => 'standard',
            'description' => $description,
            'lines' => array_map(static fn (array $line): array => ['account_id' => $line[0]->id, 'debit_amount' => $line[1], 'credit_amount' => $line[2], 'description' => $description], $lines),
        ], $actorId);
    }

    private function account(string $code, string $name, string $type, string $normalBalance): ChartOfAccount
    {
        $tenantId = (string) $this->tenantContext->getTenantId();

        return ChartOfAccount::withoutGlobalScopes()->firstOrCreate(
            ['tenant_id' => $tenantId, 'account_code' => $code],
            ['id' => (string) Str::uuid7(), 'name' => $name, 'account_class' => $type, 'account_type' => $type, 'normal_balance' => $normalBalance, 'currency' => TenantAccountingCurrency::of($tenantId), 'is_active' => true],
        );
    }
}
