<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Domain\Enums;

/** The documents and movements an RMA generates along its lifecycle. */
enum RmaDocumentType: string
{
    case ReturnLabel = 'return_label';
    case StockMovement = 'stock_movement';
    case SupplierReturn = 'supplier_return';
    case CreditNote = 'credit_note';
    case PosReturnReceipt = 'pos_return_receipt';
    case RefundPayment = 'refund_payment';
    case ReplacementOrder = 'replacement_order';
    case GiftCardTransaction = 'gift_card_transaction';
    case CommissionReversal = 'commission_reversal';
    case LoyaltyReversal = 'loyalty_reversal';
}
