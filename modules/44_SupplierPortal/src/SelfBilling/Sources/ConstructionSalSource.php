<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Sources;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\ConstructionTrades\Models\Subcontract;
use Modules\ConstructionTrades\Models\SubcontractCertification;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\SelfBilling\Contracts\SalSourceInterface;
use Modules\SupplierPortal\SelfBilling\Enums\SourceType;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingMath;
use Modules\SupplierPortal\SelfBilling\Support\SourceItem;

/**
 * Work progress statements (SAL) certified to a subcontractor of the construction trades module. A subcontractor is the
 * same party as the supplier when both point to the same contact; only active or completed subcontracts bill. Each
 * certification is one source: quantity 1, the certified amount as unit price, the VAT rate and nature of the agreement.
 */
final class ConstructionSalSource implements SalSourceInterface
{
    public function type(): SourceType
    {
        return SourceType::Sal;
    }

    public function unbilled(SelfBillingAgreement $agreement, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $certifications = $this->query($agreement)
            ->whereDate('certified_on', '>=', $from->toDateString())
            ->whereDate('certified_on', '<=', $to->toDateString())
            ->get();

        return $this->items($agreement, $certifications);
    }

    public function unbilledByIds(SelfBillingAgreement $agreement, array $sourceIds): array
    {
        if ($sourceIds === []) {
            return [];
        }

        return $this->items($agreement, $this->query($agreement)->whereIn('id', $sourceIds)->get());
    }

    /**
     * @return Builder<SubcontractCertification>
     */
    private function query(SelfBillingAgreement $agreement): Builder
    {
        $supplier = Supplier::query()->where('tenant_id', $agreement->tenant_id)->find($agreement->supplier_id);
        $contactId = $supplier !== null ? (string) ($supplier->contact_id ?? $supplier->id) : (string) $agreement->supplier_id;

        $subcontractIds = Subcontract::query()
            ->where('tenant_id', $agreement->tenant_id)
            ->whereIn('status', ['active', 'completed'])
            ->whereHas('subcontractor', static fn (Builder $subcontractor) => $subcontractor->where('contact_id', $contactId))
            ->pluck('id');

        $claimed = DB::table('sp_self_billing_source_links')
            ->where('tenant_id', $agreement->tenant_id)
            ->where('source_kind', SourceType::Sal->kind())
            ->select('source_id');

        return SubcontractCertification::query()
            ->where('tenant_id', $agreement->tenant_id)
            ->whereIn('subcontract_id', $subcontractIds)
            ->whereNotIn('id', $claimed);
    }

    /**
     * @param  Collection<int, SubcontractCertification>  $certifications
     * @return list<SourceItem>
     */
    private function items(SelfBillingAgreement $agreement, Collection $certifications): array
    {
        $contracts = Subcontract::query()->whereIn('id', $certifications->pluck('subcontract_id')->unique()->values())->get()->keyBy('id');
        $rate = SelfBillingMath::rate($agreement->default_vat_rate ?? '0');
        $items = [];

        foreach ($certifications as $certification) {
            $amount = SelfBillingMath::amount((string) $certification->amount);

            if (! Decimal::isPositive($amount)) {
                continue;
            }

            $contract = $contracts->get($certification->subcontract_id);
            $description = (string) ($certification->getAttribute('description') ?? '');
            $contractDescription = $contract !== null ? (string) $contract->getAttribute('description') : '';

            $rawCertifiedOn = $certification->getAttribute('certified_on');
            $certifiedOn = $rawCertifiedOn === null ? null : CarbonImmutable::parse((string) $rawCertifiedOn);

            $items[] = new SourceItem(
                kind: SourceType::Sal->kind(),
                sourceId: (string) $certification->id,
                headerId: (string) $certification->subcontract_id,
                reference: 'SAL '.($certifiedOn?->format('Y-m-d') ?? ''),
                description: trim($contractDescription !== '' ? $contractDescription.' - '.$description : $description),
                quantity: '1.0000',
                uom: null,
                unitPrice: SelfBillingMath::plain($amount, 4),
                netAmount: $amount,
                vatRate: $rate,
                vatNature: Decimal::isZero($rate) ? $agreement->default_vat_nature : null,
                performanceDate: $certifiedOn?->toDateString() ?? CarbonImmutable::today()->toDateString(),
                currency: (string) $agreement->currency,
            );
        }

        usort($items, static fn (SourceItem $a, SourceItem $b): int => [$a->performanceDate, $a->sourceId] <=> [$b->performanceDate, $b->sourceId]);

        return $items;
    }
}
