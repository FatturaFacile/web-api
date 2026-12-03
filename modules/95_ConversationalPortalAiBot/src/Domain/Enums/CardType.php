<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Interactive rich card rendered inside a chat bubble.
 */
enum CardType: string
{
    case InvoiceCard = 'invoice_card';
    case OrderShipmentCard = 'order_shipment_card';
    case PaymentLinkCard = 'payment_link_card';
    case StockAvailabilityCard = 'stock_availability_card';
    case TicketCreatedCard = 'ticket_created_card';
    case AppointmentCard = 'appointment_card';
    case RagCitationCard = 'rag_citation_card';
}
