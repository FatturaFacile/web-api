<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Handlers;

use App\Models\Contact;
use Illuminate\Support\Facades\DB;
use Modules\Returns\Support\Decimal;
use Modules\RmaEngine\Application\Commands\SettleRmaFinancialResolutionCommand;
use Modules\RmaEngine\Application\Contracts\CreditNoteGateway;
use Modules\RmaEngine\Application\Contracts\PosReturnGateway;
use Modules\RmaEngine\Application\Contracts\RefundPaymentGateway;
use Modules\RmaEngine\Application\Contracts\ReplacementOrderGateway;
use Modules\RmaEngine\Application\Contracts\StoreCreditGateway;
use Modules\RmaEngine\Application\Services\RmaLedger;
use Modules\RmaEngine\Application\Services\RmaStateMachine;
use Modules\RmaEngine\Application\Services\SettlementPlanner;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Application\Support\SettlementPlan;
use Modules\RmaEngine\Domain\Enums\FinancialResolution;
use Modules\RmaEngine\Domain\Enums\RmaDocumentType;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Events\RmaRefundSettled;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaLinkedDocument;

/**
 * Settles an inspected return. The credit note lines produce one fiscal document (TD04 for Italy, Gutschrift for Switzerland, or the Documento
 * Commerciale di Reso of a POS receipt) and optionally the bank refund order; replacement lines produce a zero-charge sales order; store credit
 * lines top up the gift card of the customer. Afterwards the commission and loyalty reversals run as listeners of RmaRefundSettled.
 */
final readonly class SettleRmaFinancialResolutionHandler
{
    public function __construct(
        private SettlementPlanner $planner,
        private RmaStateMachine $machine,
        private RmaLedger $ledger,
        private CreditNoteGateway $creditNotes,
        private PosReturnGateway $posReturns,
        private RefundPaymentGateway $refunds,
        private ReplacementOrderGateway $replacements,
        private StoreCreditGateway $storeCredit,
    ) {}

    public function preview(string $tenantId, string $rmaId, array $resolutions): SettlementPlan
    {
        $rma = RmaAuthorization::query()->with('lines')->where('tenant_id', $tenantId)->whereKey($rmaId)->firstOrFail();

        return $this->planner->plan($rma, $resolutions);
    }

    public function handle(SettleRmaFinancialResolutionCommand $command): RmaAuthorization
    {
        $ratio = '0';
        $rma = DB::transaction(function () use ($command, &$ratio): RmaAuthorization {
            $rma = RmaAuthorization::query()->with('lines')->whereKey($command->rmaId)->lockForUpdate()->firstOrFail();
            $plan = $this->planner->plan($rma, $command->resolutions);
            $byLine = collect($plan->lines)->keyBy('line_id');
            $documents = [];

            foreach ($rma->lines as $line) {
                $row = $byLine->get((string) $line->id);
                $line->update([
                    'financial_resolution' => FinancialResolution::from($row['financial_resolution']),
                    'restocking_fee_percent' => $row['restocking_fee_percent'],
                    'restocking_fee_amount' => $row['restocking_fee_amount'],
                    'net_refund_amount' => $row['net_refund_amount'],
                    'replacement_product_id' => $row['replacement_product_id'],
                    'settled_at' => now(),
                ]);
            }

            $creditRows = $this->rows($plan, FinancialResolution::CreditNoteRefund);
            $creditGross = '0';

            if ($creditRows !== []) {
                $documents[] = $this->creditDocument($rma, $plan, $creditRows, $command);
                $creditGross = $plan->totals['credit_note_gross'];

                if ($command->refundMethod === SettleRmaFinancialResolutionCommand::RefundBankTransfer && Decimal::isPositive($creditGross) && $rma->original_pos_order_id === null) {
                    $payment = $this->bankRefund($rma, $creditGross, $command);

                    if ($payment !== null) {
                        $documents[] = [RmaDocumentType::RefundPayment, null, $payment];
                    }
                }
            }

            $replacementRows = $this->rows($plan, FinancialResolution::ReplacementShipment);

            if ($replacementRows !== []) {
                $result = $this->replacements->create($rma, array_map(fn (array $row): array => [
                    'product_id' => $row['replacement_product_id'],
                    'description' => $row['description'],
                    'quantity' => $row['quantity'],
                    'tax_rate' => $row['tax_rate'],
                ], $replacementRows), $command->userId);
                $documents[] = [RmaDocumentType::ReplacementOrder, null, $result];
            }

            if ($this->rows($plan, FinancialResolution::StoreCreditGiftCard) !== []) {
                $documents[] = [RmaDocumentType::GiftCardTransaction, null, $this->storeCredit->credit($rma, $plan->totals['store_credit_gross'])];
            }

            foreach ($documents as [$type, $lineId, $result]) {
                RmaLinkedDocument::create([
                    'tenant_id' => $rma->tenant_id,
                    'rma_id' => $rma->id,
                    'rma_line_id' => $lineId,
                    'document_type' => $type,
                    'document_id' => $result->documentId,
                    'reference' => $result->reference,
                    'amount' => $result->amount,
                    'meta' => $result->meta === [] ? null : $result->meta,
                ]);
            }

            $refund = Decimal::add($plan->totals['credit_note_gross'], $plan->totals['store_credit_gross']);
            $rma->update([
                'total_refund_amount' => Decimal::round($refund, 2),
                'settlement_summary' => ['totals' => $plan->totals, 'fiscal' => $plan->advice->toArray(), 'clawbacks' => $plan->clawbacks],
            ]);
            $this->machine->transition($rma, RmaStatus::Settled, $command->userId, null, ['total_refund_amount' => Decimal::round($refund, 2)]);
            $this->ledger->record('rma.settled', $rma, ['total_refund_amount' => Decimal::round($refund, 2), 'currency' => $rma->currency]);
            $ratio = Decimal::isPositive($plan->totals['revenue_base']) ? (string) $plan->clawbacks['ratio'] : '0';

            return $rma->refresh()->load('lines');
        });

        if (Decimal::isPositive($ratio)) {
            RmaRefundSettled::dispatch((string) $rma->id, (string) $rma->tenant_id, $ratio);
        }

        return $rma;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function rows(SettlementPlan $plan, FinancialResolution $resolution): array
    {
        return array_values(array_filter($plan->lines, static fn (array $row): bool => $row['financial_resolution'] === $resolution->value));
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     * @return array{0: RmaDocumentType, 1: string|null, 2: GatewayResult}
     */
    private function creditDocument(RmaAuthorization $rma, SettlementPlan $plan, array $rows, SettleRmaFinancialResolutionCommand $command): array
    {
        if ($rma->original_pos_order_id !== null) {
            $lines = array_map(static fn (array $row): array => [
                'pos_line_id' => (string) $rma->lines->firstWhere('id', $row['line_id'])?->original_pos_line_id,
                'quantity' => $row['quantity'],
            ], $rows);

            return [RmaDocumentType::PosReturnReceipt, null, $this->posReturns->issue($rma, $lines)];
        }

        $items = array_map(static function (array $row): array {
            $quantity = $row['quantity'];
            $unit = Decimal::isPositive($quantity) ? Decimal::round(Decimal::div($row['net_refund_amount'], $quantity), 4) : '0';

            return [
                'line_id' => $row['line_id'],
                'product_id' => $row['product_id'],
                'description' => $row['description'],
                'quantity' => $quantity,
                'unit_price' => $unit,
                'tax_rate' => $row['tax_rate'],
                'natura' => $row['natura'],
            ];
        }, $rows);

        return [RmaDocumentType::CreditNote, null, $this->creditNotes->issue($rma, $items, $plan->advice, $command->issueCreditNoteNow, $command->userId)];
    }

    private function bankRefund(RmaAuthorization $rma, string $amount, SettleRmaFinancialResolutionCommand $command): ?GatewayResult
    {
        $customer = Contact::query()->find($rma->customer_id);
        $iban = $command->refundIban ?? $customer?->iban;

        if ($iban === null || $iban === '') {
            throw RmaError::on('refund_iban', 'settle.iban_required');
        }

        $name = trim((string) ($customer?->company_name ?: ($customer?->first_name.' '.$customer?->last_name)));

        return $this->refunds->prepare($rma, $amount, $name === '' ? $rma->rma_number : $name, $iban, __('rma_errors.settle.refund_reference', ['rma' => $rma->rma_number]), $command->userId);
    }
}
