<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\InternationalTaxEngine\Application\Services\ThresholdTracker;
use Modules\InternationalTaxEngine\Domain\Enums\OssRegimeType;
use Modules\InternationalTaxEngine\Domain\Enums\ReturnStatus;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\Services\EuCountries;
use Modules\InternationalTaxEngine\Domain\Services\Money;
use Modules\InternationalTaxEngine\Models\CrossBorderTransaction;
use Modules\InternationalTaxEngine\Models\OssReturn;
use Modules\InternationalTaxEngine\Models\OssReturnLine;

/**
 * Compiles the quarterly OSS / IOSS return: takes the ledger lines of the regime whose supply date falls in the quarter (invoices and credit notes, already
 * converted to euro with the ECB rate of the transaction date), groups them by Member State of consumption, tax category and rate, and stores the return with
 * its lines. The lines stay out of the domestic periodic settlement (LIPE). Compiling again rebuilds a draft, validated or exported return; a submitted
 * return is final.
 */
final readonly class CompileQuarterlyOssIossDeclarationHandler
{
    public function __construct(private ThresholdTracker $thresholds) {}

    public function handle(CompileQuarterlyOssIossDeclarationCommand $command): OssReturn
    {
        $quarter = EuCountries::quarter($command->quarterPeriod);

        if ($quarter['year'] === 0) {
            throw TaxEngineException::because('invalid_quarter', ['quarter' => $command->quarterPeriod]);
        }

        $regime = $command->regimeType === OssRegimeType::Ioss ? 'ioss' : 'oss_union';

        return DB::transaction(function () use ($command, $quarter, $regime): OssReturn {
            $return = OssReturn::query()->where('regime_type', $command->regimeType->value)->where('quarter_period', $command->quarterPeriod)->first();

            if ($return !== null && $return->status === ReturnStatus::Submitted) {
                throw TaxEngineException::because('return_locked', ['quarter' => $command->quarterPeriod], 409);
            }

            if ($return === null) {
                $return = OssReturn::create([
                    'regime_type' => $command->regimeType->value,
                    'quarter_period' => $command->quarterPeriod,
                    'period_start_date' => $quarter['start'],
                    'period_end_date' => $quarter['end'],
                    'member_state_of_identification' => $this->thresholds->settings()->fiscal_country,
                    'status' => ReturnStatus::Draft->value,
                    'created_by' => $command->actorUserId,
                ]);
            } else {
                CrossBorderTransaction::query()->where('oss_return_id', $return->id)->update(['oss_return_id' => null]);
                OssReturnLine::query()->where('oss_return_id', $return->id)->forceDelete();
            }

            $transactions = CrossBorderTransaction::query()
                ->where('regime', $regime)
                ->whereDate('supply_date', '>=', $quarter['start'])
                ->whereDate('supply_date', '<=', $quarter['end'])
                ->whereNull('oss_return_id')
                ->get();

            /** @var array<string, array{country: string, category: string, rate: string, base: int, vat: int, documents: array<string, true>}> $groups */
            $groups = [];

            foreach ($transactions as $transaction) {
                $key = $transaction->ship_to_country.'|'.$transaction->tax_category.'|'.$transaction->vat_rate;
                $groups[$key] ??= ['country' => $transaction->ship_to_country, 'category' => (string) $transaction->tax_category, 'rate' => (string) $transaction->vat_rate, 'base' => 0, 'vat' => 0, 'documents' => []];
                $groups[$key]['base'] += Money::toMinor((string) $transaction->net_amount_eur);
                $groups[$key]['vat'] += Money::toMinor((string) $transaction->vat_amount_eur);
                $groups[$key]['documents'][$transaction->document_number] = true;
            }

            ksort($groups);
            $base = 0;
            $vat = 0;

            foreach ($groups as $group) {
                OssReturnLine::create([
                    'oss_return_id' => $return->id,
                    'country_iso2' => $group['country'],
                    'tax_category' => $group['category'],
                    'vat_rate_applied' => $group['rate'],
                    'taxable_base_eur' => Money::fromMinor($group['base']),
                    'vat_amount_eur' => Money::fromMinor($group['vat']),
                    'invoice_count' => count($group['documents']),
                    'created_by' => $command->actorUserId,
                ]);
                $base += $group['base'];
                $vat += $group['vat'];
            }

            if ($transactions->isNotEmpty()) {
                CrossBorderTransaction::query()->whereIn('id', $transactions->pluck('id')->all())->update(['oss_return_id' => $return->id]);
            }

            $return->forceFill([
                'total_taxable_base_eur' => Money::fromMinor($base),
                'total_oss_vat_payable_eur' => Money::fromMinor($vat),
                'transaction_count' => $transactions->count(),
                'status' => $groups === [] ? ReturnStatus::Draft->value : ReturnStatus::Validated->value,
                'exported_xml_file_id' => null,
            ])->save();

            return $return->load('lines');
        });
    }
}
