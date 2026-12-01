<?php

declare(strict_types=1);

namespace Modules\Contracts\Services;

use App\Models\PassiveInvoice;
use Carbon\CarbonImmutable;
use Illuminate\Validation\ValidationException;
use Modules\Contracts\Domain\Enums\LinkedModuleCode;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractLinkedRecord;
use Modules\GeneralLedger\Models\Accrual;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\SupplierContract;
use Modules\SubscriptionBilling\Models\Subscription;

/**
 * Integrates Mod 098 CLM ContractAgreement with Mod 039 (Subscriptions), Mod 049 (Blanket POs),
 * Mod 015 (Vendor Bills / Passive Invoices), and Mod 022 (Accruals & Deferrals).
 */
final class ClmExternalModuleBridgeService
{
    /**
     * @return array{entity_type: string, reference: string, committed_amount: string, consumed_amount: string, currency: string}
     */
    public function resolveTarget(string $tenantId, LinkedModuleCode $moduleCode, string $entityId): array
    {
        return match ($moduleCode) {
            LinkedModuleCode::MOD_039_SUBSCRIPTION => $this->resolveSubscription($tenantId, $entityId),
            LinkedModuleCode::MOD_049_BLANKET_PO => $this->resolveBlanketPo($tenantId, $entityId),
            LinkedModuleCode::MOD_015_VENDOR_BILL => $this->resolveVendorBill($tenantId, $entityId),
            LinkedModuleCode::MOD_022_ACCRUAL => $this->resolveAccrual($tenantId, $entityId),
        };
    }

    public function refreshConsumedContractValue(ContractAgreement $contract): void
    {
        $consumed = (float) $contract->linkedRecords()
            ->whereIn('module_code', [
                LinkedModuleCode::MOD_015_VENDOR_BILL->value,
                LinkedModuleCode::MOD_049_BLANKET_PO->value,
                LinkedModuleCode::MOD_039_SUBSCRIPTION->value,
            ])
            ->sum('consumed_amount');

        $contract->forceFill([
            'consumed_contract_value' => number_format($consumed, 4, '.', ''),
        ])->saveQuietly();
    }

    /**
     * Propagates contract indexation (CH_LIK / IT_ISTAT_FOI) to linked Mod 039 subscriptions and Mod 049 blanket POs.
     *
     * @return int number of external records updated
     */
    public function propagateIndexation(ContractAgreement $contract, string $appliedPct, CarbonImmutable $effectiveDate): int
    {
        $pct = (float) $appliedPct;
        if ($pct === 0.0) {
            return 0;
        }

        $factor = 1.0 + ($pct / 100.0);
        $updated = 0;

        $links = $contract->linkedRecords()->where('sync_indexation', true)->get();

        foreach ($links as $link) {
            if ($link->module_code === LinkedModuleCode::MOD_039_SUBSCRIPTION) {
                $subscription = Subscription::withoutGlobalScopes()
                    ->where('tenant_id', $contract->tenant_id)
                    ->find($link->linked_entity_id);

                if ($subscription !== null) {
                    $newMrr = number_format((float) $subscription->mrr * $factor, 4, '.', '');
                    $newArr = number_format((float) $subscription->arr * $factor, 4, '.', '');
                    $meta = $subscription->metadata ?? [];
                    $meta['clm_last_indexation'] = [
                        'contract_id' => $contract->id,
                        'rule' => $contract->indexation_rule->value,
                        'applied_pct' => $appliedPct,
                        'effective_date' => $effectiveDate->toDateString(),
                    ];

                    $subscription->update([
                        'mrr' => $newMrr,
                        'arr' => $newArr,
                        'last_indexed_at' => $effectiveDate,
                        'next_indexation_date' => $effectiveDate->addYear(),
                        'metadata' => $meta,
                    ]);

                    $link->update([
                        'committed_amount' => number_format((float) $link->committed_amount * $factor, 4, '.', ''),
                        'last_synced_at' => now(),
                    ]);
                    $updated++;
                }
            } elseif ($link->module_code === LinkedModuleCode::MOD_049_BLANKET_PO) {
                $supplierContract = SupplierContract::withoutGlobalScopes()
                    ->where('tenant_id', $contract->tenant_id)
                    ->find($link->linked_entity_id);

                if ($supplierContract !== null) {
                    $newCommitted = number_format((float) $supplierContract->total_committed_amount * $factor, 2, '.', '');
                    $supplierContract->update(['total_committed_amount' => $newCommitted]);

                    $link->update([
                        'committed_amount' => number_format((float) $newCommitted, 4, '.', ''),
                        'last_synced_at' => now(),
                    ]);
                    $updated++;
                }
            }
        }

        return $updated;
    }

    /**
     * @return array{entity_type: string, reference: string, committed_amount: string, consumed_amount: string, currency: string}
     */
    private function resolveSubscription(string $tenantId, string $entityId): array
    {
        $sub = Subscription::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($entityId);
        if ($sub === null) {
            throw ValidationException::withMessages(['linked_entity_id' => __('contracts.clm.linked_record_not_found')]);
        }

        return [
            'entity_type' => Subscription::class,
            'reference' => (string) $sub->subscription_number,
            'committed_amount' => number_format((float) $sub->arr, 4, '.', ''),
            'consumed_amount' => number_format((float) $sub->mrr, 4, '.', ''),
            'currency' => (string) ($sub->currency ?: 'CHF'),
        ];
    }

    /**
     * @return array{entity_type: string, reference: string, committed_amount: string, consumed_amount: string, currency: string}
     */
    private function resolveBlanketPo(string $tenantId, string $entityId): array
    {
        $sc = SupplierContract::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($entityId);
        if ($sc !== null) {
            return [
                'entity_type' => SupplierContract::class,
                'reference' => (string) $sc->contract_number,
                'committed_amount' => number_format((float) $sc->total_committed_amount, 4, '.', ''),
                'consumed_amount' => number_format((float) $sc->consumed_amount, 4, '.', ''),
                'currency' => 'CHF',
            ];
        }

        $po = PurchaseOrder::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($entityId);
        if ($po !== null) {
            $amt = number_format((float) ($po->total_amount ?? $po->total_gross ?? 0), 4, '.', '');

            return [
                'entity_type' => PurchaseOrder::class,
                'reference' => (string) ($po->po_number ?? $po->order_number),
                'committed_amount' => $amt,
                'consumed_amount' => $amt,
                'currency' => (string) ($po->currency ?: 'CHF'),
            ];
        }

        throw ValidationException::withMessages(['linked_entity_id' => __('contracts.clm.linked_record_not_found')]);
    }

    /**
     * @return array{entity_type: string, reference: string, committed_amount: string, consumed_amount: string, currency: string}
     */
    private function resolveVendorBill(string $tenantId, string $entityId): array
    {
        $bill = PassiveInvoice::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($entityId);
        if ($bill === null) {
            throw ValidationException::withMessages(['linked_entity_id' => __('contracts.clm.linked_record_not_found')]);
        }

        $amt = number_format((float) ($bill->total_amount ?? 0), 4, '.', '');

        return [
            'entity_type' => PassiveInvoice::class,
            'reference' => (string) $bill->invoice_number,
            'committed_amount' => $amt,
            'consumed_amount' => $amt,
            'currency' => (string) ($bill->currency ?: 'EUR'),
        ];
    }

    /**
     * @return array{entity_type: string, reference: string, committed_amount: string, consumed_amount: string, currency: string}
     */
    private function resolveAccrual(string $tenantId, string $entityId): array
    {
        $accrual = Accrual::withoutGlobalScopes()->where('tenant_id', $tenantId)->find($entityId);
        if ($accrual === null) {
            throw ValidationException::withMessages(['linked_entity_id' => __('contracts.clm.linked_record_not_found')]);
        }

        $amt = number_format((float) ($accrual->total_amount ?? $accrual->amount ?? 0), 4, '.', '');

        return [
            'entity_type' => Accrual::class,
            'reference' => (string) ($accrual->accrual_type ?? $accrual->id),
            'committed_amount' => $amt,
            'consumed_amount' => number_format((float) ($accrual->recognized_amount ?? 0), 4, '.', ''),
            'currency' => 'CHF',
        ];
    }
}
