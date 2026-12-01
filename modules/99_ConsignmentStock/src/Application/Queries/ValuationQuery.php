<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Queries;

use App\Models\Contact;
use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Modules\ConsignmentStock\Application\Services\LotValuation;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Domain\Fiscal\FiscalStrategyResolver;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;

/**
 * Year end valuation split: the own goods at third parties stay on the balance sheet (OIC 13, CO Art. 959c), the goods of third parties at our premises are kept
 * off the assets and shown for the insurance value only.
 */
final class ValuationQuery
{
    public function __construct(
        private readonly LotValuation $valuation,
        private readonly FiscalStrategyResolver $strategies,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function execute(): array
    {
        $lots = ConsignmentStockLotPosition::query()
            ->with('agreement')
            ->whereIn('status', LotStatus::openValues())
            ->where('remaining_open_qty_at_partner', '>', 0)
            ->get();
        $products = Product::query()->whereIn('id', $lots->pluck('product_id')->unique()->all())->get()->keyBy('id');
        $partners = Contact::query()->whereIn('id', $lots->pluck('agreement.partner_id')->filter()->unique()->all())->get()->keyBy('id');

        $lines = [];
        $balanceSheet = 0.0;
        $insurance = 0.0;

        foreach ($lots as $lot) {
            $agreement = $lot->agreement;
            $product = $products[$lot->product_id] ?? null;
            $treatment = $this->strategies->for($agreement->fiscal_jurisdiction)->valuationTreatment($agreement->direction);
            $value = $this->valuation->value($lot, $product, $agreement->direction);
            $key = $agreement->id.'|'.$lot->product_id;
            $partner = $partners[$agreement->partner_id] ?? null;

            $line = $lines[$key] ?? [
                'agreement_id' => (string) $agreement->id,
                'partner_name' => (string) ($partner?->company_name ?: trim((string) $partner?->first_name.' '.(string) $partner?->last_name)),
                'direction' => $agreement->direction->value,
                'product_id' => (string) $lot->product_id,
                'product_name' => (string) $product?->name,
                'qty' => 0.0,
                'unit_cost' => $this->valuation->unitValue($lot, $product, $agreement->direction),
                'value' => 0.0,
                'treatment' => $treatment,
            ];
            $line['qty'] = round($line['qty'] + $lot->remaining_open_qty_at_partner, 4);
            $line['value'] = round($line['value'] + $value, 2);
            $lines[$key] = $line;

            if ($treatment === 'balance_sheet') {
                $balanceSheet += $value;
            } else {
                $insurance += $value;
            }
        }

        $jurisdiction = $this->strategies->jurisdictionFor($this->tenantContext->getTenant()?->country);

        return [
            'currency' => (string) ($this->tenantContext->getTenant()?->default_currency ?? 'EUR'),
            'balance_sheet' => ['our_stock_at_third_parties_value' => round($balanceSheet, 2)],
            'insurance_only' => ['third_party_stock_at_our_premises_value' => round($insurance, 2)],
            'lines' => array_values($lines),
            'legal_basis_note_key' => 'CONSIGNMENT.LEGAL.'.$this->strategies->for($jurisdiction)->legalBasisKey(),
        ];
    }
}
