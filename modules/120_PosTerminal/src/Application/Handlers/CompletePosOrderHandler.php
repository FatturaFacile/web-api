<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Handlers;

use App\Models\Contact;
use App\Models\Warehouse;
use App\Services\Sales\DocumentNumberingService;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Facades\DB;
use Modules\PosTerminal\Application\Commands\CompletePosOrderCommand;
use Modules\PosTerminal\Application\Services\PosInvoicingService;
use Modules\PosTerminal\Application\Services\PosOrderPreparer;
use Modules\PosTerminal\Application\Services\PosStockGuard;
use Modules\PosTerminal\Application\Services\PosTenderService;
use Modules\PosTerminal\Domain\Enums\DocumentType;
use Modules\PosTerminal\Domain\Enums\OrderStatus;
use Modules\PosTerminal\Domain\Enums\SyncStatus;
use Modules\PosTerminal\Domain\Enums\TenderType;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Domain\Services\TenderSettlement;
use Modules\PosTerminal\Models\PosOrder;
use Modules\PosTerminal\Models\PosOrderLine;
use Modules\PosTerminal\Models\PosPaymentLine;
use Throwable;

/**
 * CompletePosOrderCommand: prices and totals the order on the server, settles the split payments (CH 0.05 rounding, change), redeems gift cards and
 * loyalty points, takes the goods out of the terminal warehouse allocating lots and serial numbers, issues the invoice or commercial document the
 * customer asked for and links everything to the order, all in one transaction. A second call with the same `client_offline_uuid` returns the stored
 * order untouched.
 */
final readonly class CompletePosOrderHandler
{
    public function __construct(
        private PosOrderPreparer $preparer,
        private TenderSettlement $settlement,
        private PosTenderService $tenders,
        private PosStockGuard $stock,
        private PosInvoicingService $invoicing,
        private DocumentNumberingService $numbering,
    ) {}

    public function handle(CompletePosOrderCommand $command): PosOrderOutcome
    {
        $uuid = (string) $command->order['client_offline_uuid'];
        $existing = $this->find($uuid);

        if ($existing instanceof PosOrder && ! $existing->status->isOpenCart()) {
            return $this->already($existing);
        }

        try {
            return DB::transaction(fn (): PosOrderOutcome => $this->complete($command, $uuid));
        } catch (UniqueConstraintViolationException) {
            // The same order arrived twice at the same time: the other request stored it.
            return $this->already($this->find($uuid) ?? throw PosException::because('order_not_found', [], 404));
        }
    }

    private function complete(CompletePosOrderCommand $command, string $uuid): PosOrderOutcome
    {
        $existing = PosOrder::query()->where('client_offline_uuid', $uuid)->lockForUpdate()->first();

        if ($existing instanceof PosOrder && ! $existing->status->isOpenCart()) {
            return $this->already($existing);
        }

        $input = $command->order;
        $input['pos_session_id'] = $existing instanceof PosOrder ? $existing->pos_session_id : $input['pos_session_id'];
        $prepared = $this->preparer->prepare($input);
        $built = $prepared['built'];
        $customer = $prepared['customer'];
        $document = $prepared['document'];
        $session = $prepared['session'];
        $terminal = $prepared['terminal'];
        $settings = $prepared['settings'];
        $customerId = $customer instanceof Contact ? (string) $customer->id : null;

        $checked = $this->tenders->prepare($this->payments($input), $customerId, $settings->loyaltyPointValue, $command->fromSync);
        $settled = $this->settlement->settle($built['total_gross'], $settings->roundsCash(), $checked['payments']);

        if ($settled['lines'] === []) {
            throw PosException::because('payment_short', ['due' => $built['total_gross'], 'paid' => '0.00']);
        }

        $warehouse = Warehouse::query()->find($terminal->warehouse_id) ?? throw PosException::because('terminal_without_warehouse');
        $conflicts = [...$checked['conflicts'], ...$this->stock->conflicts($warehouse, $built['lines'])];
        $number = $existing->order_number ?? $this->numbering->next('pos_order')['number'];

        $order = $this->store($existing, $input, $prepared, $uuid, $number, $settled, $command->userId);
        $this->tenders->redeem($settled['lines'], $customerId, $number, (string) $order->id, $command->userId);
        $this->stock->issue($order, $warehouse, $customerId);

        $paidInMoney = array_reduce(
            $settled['lines'],
            static fn (string $sum, array $line): string => in_array($line['tender_type'], [TenderType::CASH, TenderType::CARD_EFT, TenderType::TWINT], true) ? PosMoney::add($sum, $line['amount']) : $sum,
            '0.00',
        );
        $this->tenders->earn($customerId, $paidInMoney, $number);

        $status = OrderStatus::PAID;
        $links = ['invoice_id' => null, 'commercial_document_id' => null];

        if ($document !== DocumentType::RECEIPT) {
            try {
                $links = DB::transaction(fn (): array => $this->invoicing->issue($order->load(['lines', 'payments']), $document, $customer, $settings->jurisdiction->currency()));
            } catch (Throwable $e) {
                if (! $command->fromSync) {
                    throw $e;
                }

                // The sale was made: keep it as a receipt and report the document the manager has to issue.
                $conflicts[] = ['code' => 'invoice_failed', 'message' => $e instanceof PosException ? $e->detail() : $e->getMessage()];
            }

            $status = $links['invoice_id'] !== null ? OrderStatus::INVOICED : OrderStatus::PAID;
        }

        $order->forceFill([
            'status' => $status,
            'linked_invoice_id' => $links['invoice_id'],
            'commercial_document_id' => $links['commercial_document_id'],
            'sync_conflict' => $conflicts !== [],
            'conflict_details' => $conflicts === [] ? null : $conflicts,
        ])->save();

        $session->increment('total_sales', (float) $built['total_gross']);

        return new PosOrderOutcome($conflicts === [] ? SyncStatus::SYNCED : SyncStatus::CONFLICT, $order->refresh()->load(['lines', 'payments']), true, $conflicts);
    }

    /**
     * @param  array<string, mixed>  $input
     * @param  array<string, mixed>  $prepared
     * @param  array{cash_rounding_adjustment: string, change_given: string, lines: list<array<string, mixed>>}  $settled
     */
    private function store(?PosOrder $existing, array $input, array $prepared, string $uuid, string $number, array $settled, ?string $userId): PosOrder
    {
        $built = $prepared['built'];
        $session = $prepared['session'];
        $attributes = [
            'order_number' => $number,
            'customer_id' => $prepared['customer']?->id,
            'price_list_id' => $built['price_list_id'],
            'subtotal_net' => $built['subtotal_net'],
            'total_vat' => $built['total_vat'],
            'total_gross' => $built['total_gross'],
            'cash_rounding_adjustment' => $settled['cash_rounding_adjustment'],
            'change_given' => $settled['change_given'],
            'status' => OrderStatus::PAID,
            'document_type' => $prepared['document'],
            'issued_at' => $input['issued_at'] ?? now(),
            'note' => $input['note'] ?? $existing->note,
            'table_label' => $input['table_label'] ?? $existing->table_label,
        ];

        if ($existing instanceof PosOrder) {
            $existing->update($attributes);
            $existing->lines()->delete();
            $order = $existing;
        } else {
            $order = PosOrder::create($attributes + [
                'tenant_id' => $session->tenant_id,
                'pos_session_id' => $session->id,
                'client_offline_uuid' => $uuid,
                'created_by' => $userId,
            ]);
        }

        foreach ($built['lines'] as $line) {
            PosOrderLine::create($line + ['tenant_id' => $session->tenant_id, 'pos_order_id' => $order->id]);
        }

        $order->payments()->delete();

        foreach ($settled['lines'] as $line) {
            PosPaymentLine::create([
                'tenant_id' => $session->tenant_id,
                'pos_order_id' => $order->id,
                'tender_type' => $line['tender_type'],
                'amount' => $line['amount'],
                'cash_tendered' => $line['cash_tendered'],
                'change_given' => $line['change_given'],
                'terminal_transaction_ref' => $line['terminal_transaction_ref'],
                'gift_card_code' => $line['gift_card_code'],
                'loyalty_points_redeemed' => $line['loyalty_points_redeemed'],
            ]);
        }

        return $order->load(['lines', 'payments']);
    }

    /**
     * @param  array<string, mixed>  $input
     * @return list<array{tender_type: TenderType, amount: string, cash_tendered: ?string, terminal_transaction_ref: ?string, gift_card_code: ?string, loyalty_points_redeemed: ?string}>
     */
    private function payments(array $input): array
    {
        return array_map(static fn (array $payment): array => [
            'tender_type' => TenderType::from((string) $payment['tender_type']),
            'amount' => PosMoney::norm($payment['amount'] ?? '0'),
            'cash_tendered' => isset($payment['cash_tendered']) ? PosMoney::norm($payment['cash_tendered']) : null,
            'terminal_transaction_ref' => $payment['terminal_transaction_ref'] ?? null,
            'gift_card_code' => $payment['gift_card_code'] ?? null,
            'loyalty_points_redeemed' => isset($payment['loyalty_points_redeemed']) ? PosMoney::norm($payment['loyalty_points_redeemed']) : null,
        ], array_values($input['payments'] ?? []));
    }

    private function find(string $uuid): ?PosOrder
    {
        return PosOrder::query()->where('client_offline_uuid', $uuid)->first();
    }

    private function already(PosOrder $order): PosOrderOutcome
    {
        return new PosOrderOutcome(SyncStatus::ALREADY_SYNCED, $order->load(['lines', 'payments']), false, []);
    }
}
