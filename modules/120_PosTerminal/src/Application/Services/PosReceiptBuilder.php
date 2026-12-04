<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\PosSession;
use App\Models\PosTerminal;
use App\Models\User;
use Modules\PosTerminal\Domain\Enums\DocumentType;
use Modules\PosTerminal\Domain\Services\OrderTotalsCalculator;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosOrder;

/**
 * Print payload of an order: a thermal or A4 receipt (MWST/IVA breakdown, payments, change, cash rounding) and the links to the invoice
 * or the Swiss QR-Bill when the customer asked for one. The clients render it; no label text is produced here.
 */
final readonly class PosReceiptBuilder
{
    public function __construct(private OrderTotalsCalculator $totals, private PosCustomerService $customers) {}

    /**
     * @return array<string, mixed>
     */
    public function build(PosOrder $order): array
    {
        $order->loadMissing(['lines', 'payments', 'customer', 'invoice']);
        $session = PosSession::query()->find($order->pos_session_id);
        $terminal = $session instanceof PosSession ? PosTerminal::query()->find($session->pos_terminal_id) : null;
        $cashier = $session instanceof PosSession ? User::query()->find($session->user_id) : null;

        $breakdown = $this->totals->calculate($order->lines->map(static fn ($line): array => [
            'quantity' => (string) $line->quantity,
            'unit_price_net' => (string) $line->unit_price_net,
            'discount_percent' => (string) $line->discount_percent,
            'vat_rate' => (string) $line->vat_rate,
        ])->all())['vat_breakdown'];

        $invoice = $order->invoice;
        $number = $invoice !== null ? (string) $invoice->invoice_number : null;

        return [
            'order_number' => $order->order_number,
            'issued_at' => $order->issued_at?->toIso8601String(),
            'status' => $order->status->value,
            'terminal' => $terminal === null ? null : ['id' => (string) $terminal->id, 'terminal_code' => $terminal->terminal_code, 'name' => $terminal->name, 'jurisdiction' => $terminal->jurisdiction],
            'cashier' => $cashier === null ? null : ['id' => (string) $cashier->id, 'name' => $cashier->name],
            'customer' => $order->customer === null ? null : $this->customers->row($order->customer),
            'lines' => $order->lines->map(static fn ($line): array => [
                'description' => $line->description,
                'quantity' => PosMoney::norm((string) $line->getRawOriginal('quantity'), 4),
                'unit_price_net' => PosMoney::norm((string) $line->getRawOriginal('unit_price_net'), 4),
                'discount_percent' => PosMoney::norm((string) $line->getRawOriginal('discount_percent')),
                'vat_rate' => PosMoney::norm((string) $line->getRawOriginal('vat_rate')),
                'line_total_gross' => PosMoney::norm((string) $line->getRawOriginal('line_total_gross')),
            ])->all(),
            'vat_breakdown' => $breakdown,
            'totals' => [
                'subtotal_net' => PosMoney::norm((string) $order->getRawOriginal('subtotal_net')),
                'total_vat' => PosMoney::norm((string) $order->getRawOriginal('total_vat')),
                'total_gross' => PosMoney::norm((string) $order->getRawOriginal('total_gross')),
                'payable_total' => $order->payableTotal(),
            ],
            'rounding' => PosMoney::norm((string) $order->getRawOriginal('cash_rounding_adjustment')),
            'payments' => $order->payments->map(static fn ($payment): array => [
                'tender_type' => $payment->tender_type->value,
                'amount' => PosMoney::norm((string) $payment->getRawOriginal('amount')),
                'cash_tendered' => $payment->cash_tendered === null ? null : PosMoney::norm((string) $payment->getRawOriginal('cash_tendered')),
                'change_given' => $payment->change_given === null ? null : PosMoney::norm((string) $payment->getRawOriginal('change_given')),
            ])->all(),
            'change_given' => PosMoney::norm((string) $order->getRawOriginal('change_given')),
            'document' => ['type' => $order->document_type->value, 'number' => $number],
            'qr_bill_url' => $order->document_type === DocumentType::SWISS_QR_BILL && $order->linked_invoice_id !== null ? '/api/v1/sales/invoices/'.$order->linked_invoice_id.'/qr-bill' : null,
        ];
    }
}
