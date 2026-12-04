<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use App\Models\PosSale;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptDraft;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptLine;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;

/**
 * Builds the draft of a sale receipt from what the till sends: the lines of a POS sale (or lines given explicitly), the tender split, the lottery
 * code and the customer, and the approved terminal payment that settled the electronic part.
 */
final class ReceiptDraftFactory
{
    /**
     * @param  array<string, mixed>  $data
     *
     * @throws FiscalComplianceException
     */
    public function forSale(FiscalPrinterDevice $device, array $data): ReceiptDraft
    {
        $sale = isset($data['pos_order_id']) ? PosSale::query()->with('items')->findOrFail((string) $data['pos_order_id']) : null;

        if ($sale !== null && $sale->status === 'refunded') {
            throw FiscalComplianceException::invalid('pos_order_id', 'order_refunded');
        }

        $lines = isset($data['lines']) && is_array($data['lines']) && $data['lines'] !== []
            ? $this->linesOf($data['lines'])
            : $this->linesOfSale($sale);

        $total = array_reduce($lines, static fn (string $sum, ReceiptLine $line): string => bcadd($sum, $line->gross(), 2), '0.00');
        $cash = $this->amount($data['cash_amount'] ?? null);
        $electronic = $this->amount($data['electronic_amount'] ?? null);

        if (isset($data['payment_terminal_transaction_id'])) {
            $electronic = $this->approvedTerminalAmount($device, (string) $data['payment_terminal_transaction_id'], $total);
            $cash = null;
        } elseif ($cash === null && $electronic === null && $sale !== null && bccomp((string) $sale->card_amount, '0', 2) > 0) {
            $electronic = bccomp((string) $sale->card_amount, $total, 2) > 0 ? $total : (string) $sale->card_amount;
        }

        return new ReceiptDraft(
            documentType: ReceiptDocumentType::SaleReceipt,
            lines: $lines,
            cashAmount: $cash,
            electronicAmount: $electronic,
            lotteryCode: $this->text($data['lottery_code'] ?? null),
            customerTaxId: $this->text($data['customer_tax_id'] ?? null),
            posOrderId: $sale?->id,
        );
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     * @return list<ReceiptLine>
     */
    public function linesOf(array $lines): array
    {
        return array_map(static fn (array $line): ReceiptLine => ReceiptLine::fromArray($line), $lines);
    }

    /**
     * @return list<ReceiptLine>
     */
    private function linesOfSale(?PosSale $sale): array
    {
        if ($sale === null) {
            return [];
        }

        return $sale->items->map(static fn ($item): ReceiptLine => new ReceiptLine(
            description: (string) ($item->description ?: __('fiscal_printers.receipt.generic_item')),
            quantity: (string) $item->quantity,
            unitPrice: (string) $item->unit_price,
            taxRate: (string) $item->tax_rate,
        ))->values()->all();
    }

    /**
     * @throws FiscalComplianceException
     */
    private function approvedTerminalAmount(FiscalPrinterDevice $device, string $transactionId, string $total): string
    {
        $transaction = PaymentTerminalTransaction::query()->find($transactionId);

        if ($transaction === null || $transaction->fiscal_device_id !== $device->id || $transaction->status !== TerminalTransactionStatus::Approved) {
            throw FiscalComplianceException::invalid('payment_terminal_transaction_id', 'terminal_not_approved');
        }

        if (bccomp((string) $transaction->amount, $total, 2) > 0) {
            throw FiscalComplianceException::invalid('payment_terminal_transaction_id', 'terminal_amount_exceeds_total');
        }

        return (string) $transaction->amount;
    }

    private function amount(mixed $value): ?string
    {
        return $value === null || $value === '' ? null : bcadd((string) $value, '0', 2);
    }

    private function text(mixed $value): ?string
    {
        return is_string($value) && trim($value) !== '' ? trim($value) : null;
    }
}
