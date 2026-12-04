<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\InternationalTaxEngine\Application\Services\ExchangeRateService;
use Modules\InternationalTaxEngine\Application\Services\ThresholdTracker;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\Services\Money;
use Modules\InternationalTaxEngine\Models\CrossBorderTransaction;

/**
 * Records the lines of a determined cross-border document. The amounts are converted with the ECB reference rate of the transaction date (EUR for the
 * OSS return and the EU threshold, CHF for the Swiss mail-order threshold); the ledger rows and the threshold snapshots are written in one transaction.
 */
final readonly class RecordCrossBorderTransactionHandler
{
    public function __construct(private DetermineLineTaxTreatmentHandler $determination, private ExchangeRateService $rates, private ThresholdTracker $thresholds) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(RecordCrossBorderTransactionCommand $command): array
    {
        $input = $command->input;

        if (strtoupper($input->sellerCountry) === strtoupper($input->shipToCountry)) {
            throw TaxEngineException::because('not_cross_border', ['country' => $input->sellerCountry]);
        }

        $outcome = $this->determination->determine($input);
        $treatment = $outcome->treatment;
        $sign = $command->documentType === 'credit_note' ? -1 : 1;
        $date = $input->supplyDate();

        /** @var list<CrossBorderTransaction> $rows */
        $rows = DB::transaction(function () use ($command, $input, $treatment, $sign, $date): array {
            $rows = [];

            foreach ($treatment->proRata->lines as $line) {
                $net = Money::toMinor($line->netAmount) * $sign;
                $vat = Money::toMinor($line->vatAmount) * $sign;

                $rows[] = CrossBorderTransaction::create([
                    'invoice_id' => $command->invoiceId,
                    'document_number' => $command->documentNumber,
                    'document_type' => $command->documentType,
                    'transaction_date' => $input->invoiceDate->toDateString(),
                    'supply_date' => $line->periodStart->toDateString(),
                    'seller_country' => strtoupper($input->sellerCountry),
                    'ship_to_country' => strtoupper($input->shipToCountry),
                    'buyer_type' => $input->buyerType->value,
                    'product_tax_group' => $input->productGroup->value,
                    'regime' => $treatment->regime,
                    'vat_code' => $treatment->vatCode->code,
                    'tax_category' => $treatment->rateVatCode->category->value,
                    'sdi_natura_code_it' => $treatment->sdiNaturaCode,
                    'currency' => strtoupper($input->currency),
                    'net_amount' => Money::fromMinor($net),
                    'net_amount_eur' => Money::fromMinor($this->rates->toEurMinor($net, $input->currency, $date)),
                    'net_amount_chf' => Money::fromMinor($this->rates->toChfMinor($net, $input->currency, $date)),
                    'vat_rate' => $line->ratePercent,
                    'vat_amount_eur' => Money::fromMinor($this->rates->toEurMinor($vat, $input->currency, $date)),
                    'lipe_excluded' => $treatment->hasFlag('lipe_excluded'),
                    'created_by' => $command->actorUserId,
                ]);
            }

            return $rows;
        });

        $this->thresholds->refresh($date);

        return $outcome->payload + [
            'ledger_entries' => array_map(static fn (CrossBorderTransaction $row): array => [
                'id' => (string) $row->id,
                'document_number' => $row->document_number,
                'supply_date' => $row->supply_date->toDateString(),
                'regime' => $row->regime,
                'net_amount_eur' => (string) $row->net_amount_eur,
                'vat_amount_eur' => (string) $row->vat_amount_eur,
            ], $rows),
        ];
    }
}
