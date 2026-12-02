<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Commands;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Application\Services\ComplianceStrategyResolver;
use Modules\PackagingCompliance\Application\Services\PackagingDictionary;
use Modules\PackagingCompliance\Application\Services\ReturnableLedgerService;
use Modules\PackagingCompliance\Domain\Enums\BillingStatus;
use Modules\PackagingCompliance\Domain\Enums\MovementType;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Models\ReturnableContainerType;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

/**
 * Bills the containers that were not returned by their due date. The deposit, excluded from VAT while the container was expected back (art. 15 DPR 633/72 in
 * Italy, art. 18 LIVA in Switzerland), becomes a taxable sale at the standard rate of the country: one sales invoice per customer and currency (a draft, or
 * issued when asked and a user is known), the oldest delivery batches are settled first and a BILLED_UNRETURNED movement lowers the balance of the customer.
 */
final class ReconcileAndBillUnreturnedContainersHandler
{
    public function __construct(
        private readonly ReturnableLedgerService $ledger,
        private readonly ComplianceStrategyResolver $strategies,
        private readonly InvoicingServiceInterface $invoicing,
        private readonly PackagingDictionary $dictionary,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array{reference_date: string, partners_billed: int, containers_billed: float, invoices: list<array<string, mixed>>}
     */
    public function handle(ReconcileAndBillUnreturnedContainersCommand $command): array
    {
        $strategy = $this->strategies->forTenant() ?? throw PackagingComplianceException::because('unsupported_country');
        $batches = $this->ledger->overdueBatches($command->referenceDate, $command->partnerId);
        $types = ReturnableContainerType::query()->whereIn('id', $batches->pluck('container_type_id')->unique()->all())->get()->keyBy('id');
        $partners = Contact::query()->whereIn('id', $batches->pluck('partner_id')->unique()->all())->get()->keyBy('id');

        $invoices = [];
        $containers = '0';

        // One invoice per customer and currency.
        $groups = $batches->groupBy(static fn (ReturnablePackagingLedgerEntry $batch): string => $batch->partner_id.'|'.$batch->currency);

        foreach ($groups as $group) {
            $partnerId = (string) $group->first()->partner_id;
            $currency = (string) $group->first()->currency;
            $partner = $partners->get($partnerId);
            $locale = $this->dictionary->language($partner->document_language ?? $this->dictionary->requestLocale());

            $result = DB::transaction(function () use ($command, $group, $partnerId, $currency, $types, $strategy, $locale): ?array {
                $lines = [];
                $billed = [];

                foreach ($group->groupBy('container_type_id') as $typeId => $typeBatches) {
                    $type = $types->get($typeId);
                    $open = $this->ledger->openBatches($partnerId, (string) $typeId, true)
                        ->filter(static fn (ReturnablePackagingLedgerEntry $batch): bool => $batch->due_return_date !== null && $batch->due_return_date->toDateString() < $command->referenceDate)
                        ->values();
                    $quantity = $open->reduce(static fn (string $sum, ReturnablePackagingLedgerEntry $batch): string => Dec::add($sum, (string) $batch->open_unreturned_qty), '0');

                    if ($type === null || ! Dec::isPositive($quantity)) {
                        continue;
                    }

                    $billed[(string) $typeId] = ['type' => $type, 'quantity' => $quantity, 'batches' => $open];
                    $lines[] = [
                        'product_id' => $type->product_id,
                        'description' => $this->dictionary->text($locale, 'PKG.PRINT.UNRETURNED_LINE', ['container' => $type->name]),
                        'quantity' => $quantity,
                        'unit_price' => (string) $type->deposit_unit_value,
                        'tax_rate' => $strategy->taxableSaleVatRate(),
                        'discount_percentage' => '0',
                        'uom' => 'EA',
                    ];
                }

                if ($lines === []) {
                    return null;
                }

                $data = [
                    'tenant_id' => (string) $this->tenantContext->getTenantId(),
                    'contact_id' => $partnerId,
                    'date' => $command->referenceDate,
                    'currency' => $currency,
                    'jurisdiction' => $strategy->country(),
                    'skip_charge_lines' => true,
                    'skip_environmental_lines' => true,
                    'notes' => $this->dictionary->text($locale, 'PKG.PRINT.UNRETURNED_NOTE', ['date' => $command->referenceDate]),
                    'created_by' => $command->userId,
                ];

                $invoice = $command->emit && $command->userId !== null
                    ? $this->invoicing->issueInvoice($data, $lines, $command->userId)
                    : $this->invoicing->createInvoice($data, $lines);

                $summary = [];

                foreach ($billed as $typeId => $entry) {
                    $previous = $this->ledger->physicalBalance($partnerId, $typeId);
                    $this->ledger->settle($entry['batches'], $entry['quantity'], true, (string) $invoice->id);

                    ReturnablePackagingLedgerEntry::create([
                        'partner_id' => $partnerId,
                        'partner_role' => 'CUSTOMER',
                        'document_type' => 'invoice',
                        'document_id' => (string) $invoice->id,
                        'document_date' => $command->referenceDate,
                        'due_return_date' => null,
                        'container_type_id' => $typeId,
                        'container_type' => $entry['type']->container_type,
                        'movement_type' => MovementType::BilledUnreturned->value,
                        'delivered_qty' => '0',
                        'returned_qty' => '0',
                        'billed_qty' => $entry['quantity'],
                        'open_unreturned_qty' => '0',
                        'balance_at_partner' => Dec::sub($previous, $entry['quantity']),
                        'deposit_unit_value' => (string) $entry['type']->deposit_unit_value,
                        'deposit_total_amount' => Dec::round(Dec::mul($entry['quantity'], (string) $entry['type']->deposit_unit_value), 4),
                        'currency' => $currency,
                        'vat_exempt_regime' => $strategy->depositRegime()->value,
                        'billing_status' => BillingStatus::OverdueBilled->value,
                        'billed_invoice_id' => (string) $invoice->id,
                        'created_by' => $command->userId,
                    ]);

                    $summary[] = ['container_type_id' => $typeId, 'code' => $entry['type']->code, 'quantity' => (float) $entry['quantity']];
                }

                return ['invoice' => $invoice, 'containers' => $summary];
            });

            if ($result === null) {
                continue;
            }

            $invoice = $result['invoice'];

            foreach ($result['containers'] as $container) {
                $containers = Dec::add($containers, (string) $container['quantity']);
            }

            $invoices[] = [
                'invoice_id' => (string) $invoice->id,
                'invoice_number' => (string) $invoice->invoice_number,
                'partner_id' => $partnerId,
                'partner_name' => $this->ledger->partnerName($partner),
                'status' => (string) $invoice->status,
                'total_gross' => (float) $invoice->total_gross,
                'currency' => (string) $invoice->currency,
                'containers' => $result['containers'],
            ];
        }

        return [
            'reference_date' => $command->referenceDate,
            'partners_billed' => count(array_unique(array_column($invoices, 'partner_id'))),
            'containers_billed' => (float) $containers,
            'invoices' => $invoices,
        ];
    }
}
