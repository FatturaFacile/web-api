<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use App\Exceptions\BusinessRuleException;
use App\Support\Database\TransactionLock;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;

/**
 * The progressive numbering of the documents of an agreement. The counter lives on the agreement row, which is locked
 * (a named transaction lock plus FOR UPDATE) while a number is reserved, so two runs generated at the same moment never
 * get the same number. With a yearly reset the counter restarts at 1 in the first document of a new year; a document
 * dated before the year of the series is refused.
 */
final class SelfBillingNumberingService
{
    /** Longest document number SDI accepts. */
    public const int MaxLength = 20;

    /**
     * Reserves the next number of the series for a document dated $date.
     *
     * @return array{number: string, year: int, sequence: int}
     */
    public function reserve(SelfBillingAgreement $agreement, CarbonImmutable $date): array
    {
        return DB::transaction(function () use ($agreement, $date): array {
            TransactionLock::acquire('self_billing_series:'.$agreement->id);
            $locked = SelfBillingAgreement::query()->whereKey($agreement->id)->lockForUpdate()->firstOrFail();
            $year = (int) $date->format('Y');

            if ($locked->series_year !== null && $year < $locked->series_year) {
                throw new BusinessRuleException(__('self_billing.errors.date_before_series_year', ['year' => $locked->series_year]));
            }

            $sequence = $locked->series_yearly_reset && $locked->series_year !== $year ? 1 : max(1, $locked->series_next_number);
            $number = $this->format($locked, $year, $sequence);

            if (strlen($number) > self::MaxLength) {
                throw new BusinessRuleException(__('self_billing.errors.number_too_long', ['max' => self::MaxLength]));
            }

            $locked->forceFill(['series_next_number' => $sequence + 1, 'series_year' => $year])->save();

            return ['number' => $number, 'year' => $year, 'sequence' => $sequence];
        });
    }

    /**
     * Gives the number of a run back when it was the last one handed out, so a document that was never issued leaves no
     * gap. Returns false (the number stays used, the run keeps it as a voided document) when a later number exists.
     */
    public function release(SelfBillingRun $run): bool
    {
        if ($run->sequence_number === null || $run->sequence_year === null) {
            return false;
        }

        return DB::transaction(function () use ($run): bool {
            TransactionLock::acquire('self_billing_series:'.$run->agreement_id);
            $agreement = SelfBillingAgreement::query()->whereKey($run->agreement_id)->lockForUpdate()->firstOrFail();

            if ($agreement->series_year !== $run->sequence_year || $agreement->series_next_number !== $run->sequence_number + 1) {
                return false;
            }

            $agreement->forceFill(['series_next_number' => $run->sequence_number])->save();

            return true;
        });
    }

    public function format(SelfBillingAgreement $agreement, int $year, int $sequence): string
    {
        $padded = str_pad((string) $sequence, max(1, $agreement->series_padding), '0', STR_PAD_LEFT);

        return $agreement->series_yearly_reset
            ? $agreement->series_prefix.$year.'/'.$padded
            : $agreement->series_prefix.'/'.$padded;
    }
}
