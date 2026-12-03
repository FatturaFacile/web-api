<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\OpenApi;

use OpenApi\Attributes as OA;

/**
 * Payloads and records of the order collaboration endpoints of the supplier portal: order workspace, change proposals,
 * advance shipping notices (ASN) and shared technical files.
 */
#[OA\Schema(schema: 'SpOrderWorkspaceLine', type: 'object', properties: [
    new OA\Property(property: 'id', description: 'Order line identifier, to use in proposals and shipping notices', type: 'string', format: 'uuid'),
    new OA\Property(property: 'line_number', type: 'integer'),
    new OA\Property(property: 'description', type: 'string'),
    new OA\Property(property: 'supplier_part_number', type: 'string', nullable: true),
    new OA\Property(property: 'uom', type: 'string'),
    new OA\Property(property: 'quantity_ordered', type: 'string', example: '100.0000'),
    new OA\Property(property: 'quantity_cancelled', type: 'string'),
    new OA\Property(property: 'quantity_received', type: 'string'),
    new OA\Property(property: 'open_quantity', description: 'Ordered less cancelled and received', type: 'string'),
    new OA\Property(property: 'quantity_on_shipping_notices', description: 'Announced on submitted notices and not yet received', type: 'string'),
    new OA\Property(property: 'shippable_quantity', description: 'Open less what is on shipping notices', type: 'string'),
    new OA\Property(property: 'max_shippable_quantity', description: 'The most a new notice may announce, over-receipt tolerance included', type: 'string'),
    new OA\Property(property: 'unit_price', type: 'string'),
    new OA\Property(property: 'tax_rate', type: 'string'),
    new OA\Property(property: 'line_net_amount', type: 'string', nullable: true),
    new OA\Property(property: 'expected_delivery_date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'confirmed_quantity', type: 'string', nullable: true),
    new OA\Property(property: 'confirmed_delivery_date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'promised_delivery_date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'is_closed', type: 'boolean'),
    new OA\Property(property: 'lot_required', description: 'A shipping notice must give the supplier lot number', type: 'boolean'),
    new OA\Property(property: 'expiry_required', description: 'A shipping notice must give the lot expiry date', type: 'boolean'),
])]
#[OA\Schema(schema: 'SpOrderWorkspace', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'order_number', type: 'string'),
    new OA\Property(property: 'status', type: 'string', enum: ['sent', 'confirmed', 'partially_received', 'received', 'closed', 'cancelled']),
    new OA\Property(property: 'date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'expected_delivery_date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'promised_delivery_date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'currency', type: 'string'),
    new OA\Property(property: 'total_net', type: 'string', nullable: true),
    new OA\Property(property: 'total_tax', type: 'string', nullable: true),
    new OA\Property(property: 'total_gross', type: 'string', nullable: true),
    new OA\Property(property: 'payment_terms_code', type: 'string', nullable: true),
    new OA\Property(property: 'incoterms', type: 'string', nullable: true),
    new OA\Property(property: 'lines', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpOrderWorkspaceLine')),
    new OA\Property(property: 'confirmation', type: 'object', nullable: true, properties: [
        new OA\Property(property: 'confirmation_number', type: 'string'),
        new OA\Property(property: 'confirmed_at', type: 'string', format: 'date'),
        new OA\Property(property: 'has_variance', type: 'boolean'),
    ]),
    new OA\Property(property: 'collaboration', type: 'object', properties: [
        new OA\Property(property: 'confirmation_state', type: 'string', enum: ['not_confirmed', 'confirmed', 'change_pending']),
        new OA\Property(property: 'open_proposal_id', type: 'string', format: 'uuid', nullable: true),
        new OA\Property(property: 'latest_proposal', type: 'object', nullable: true),
        new OA\Property(property: 'can_confirm', type: 'boolean'),
        new OA\Property(property: 'can_propose_change', type: 'boolean'),
        new OA\Property(property: 'can_create_asn', type: 'boolean'),
        new OA\Property(property: 'attachments_count', type: 'integer'),
    ]),
])]
#[OA\Schema(schema: 'SpConfirmOrderRequest', type: 'object', properties: [
    new OA\Property(property: 'confirmation_number', description: 'Reference of the supplier; defaults to CONF-<order number>', type: 'string', nullable: true),
    new OA\Property(property: 'notes', type: 'string', nullable: true),
])]
#[OA\Schema(schema: 'SpOrderChangeProposalRequest', required: ['lines'], type: 'object', properties: [
    new OA\Property(property: 'header_note', type: 'string', nullable: true),
    new OA\Property(property: 'lines', type: 'array', items: new OA\Items(required: ['purchase_order_line_id'], properties: [
        new OA\Property(property: 'purchase_order_line_id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'quantity', description: 'Proposed quantity (above zero, not below the received one, up to 4 decimals)', type: 'string', nullable: true),
        new OA\Property(property: 'unit_price', description: 'Proposed net unit price (up to 4 decimals)', type: 'string', nullable: true),
        new OA\Property(property: 'delivery_date', description: 'Proposed delivery date, today or later', type: 'string', format: 'date', nullable: true),
        new OA\Property(property: 'note', type: 'string', nullable: true),
    ], type: 'object')),
])]
#[OA\Schema(schema: 'SpOrderChangeProposal', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'status', type: 'string', enum: ['PENDING', 'APPROVED', 'REJECTED', 'WITHDRAWN']),
    new OA\Property(property: 'purchase_order_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'purchase_order', type: 'object', properties: [
        new OA\Property(property: 'id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'order_number', type: 'string'),
        new OA\Property(property: 'status', type: 'string'),
        new OA\Property(property: 'currency', type: 'string'),
    ]),
    new OA\Property(property: 'supplier_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'supplier_name', type: 'string'),
    new OA\Property(property: 'header_note', type: 'string', nullable: true),
    new OA\Property(property: 'submitted_at', type: 'string', format: 'date-time', nullable: true),
    new OA\Property(property: 'original_total_net', type: 'string'),
    new OA\Property(property: 'proposed_total_net', type: 'string'),
    new OA\Property(property: 'total_variance_percent', type: 'string', nullable: true),
    new OA\Property(property: 'decided_by', type: 'string', format: 'uuid', nullable: true),
    new OA\Property(property: 'decided_at', type: 'string', format: 'date-time', nullable: true),
    new OA\Property(property: 'decision_reason', type: 'string', nullable: true),
    new OA\Property(property: 'withdrawn_at', type: 'string', format: 'date-time', nullable: true),
    new OA\Property(property: 'confirmation_id', type: 'string', format: 'uuid', nullable: true),
    new OA\Property(property: 'can_withdraw', type: 'boolean'),
    new OA\Property(property: 'lines', type: 'array', items: new OA\Items(properties: [
        new OA\Property(property: 'id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'purchase_order_line_id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'line_number', type: 'integer'),
        new OA\Property(property: 'description', type: 'string', nullable: true),
        new OA\Property(property: 'uom', type: 'string', nullable: true),
        new OA\Property(property: 'original', type: 'object', properties: [
            new OA\Property(property: 'quantity', type: 'string'),
            new OA\Property(property: 'unit_price', type: 'string'),
            new OA\Property(property: 'delivery_date', type: 'string', format: 'date', nullable: true),
        ]),
        new OA\Property(property: 'proposed', description: 'null for what the supplier leaves unchanged', type: 'object', properties: [
            new OA\Property(property: 'quantity', type: 'string', nullable: true),
            new OA\Property(property: 'unit_price', type: 'string', nullable: true),
            new OA\Property(property: 'delivery_date', type: 'string', format: 'date', nullable: true),
        ]),
        new OA\Property(property: 'variance', type: 'object', properties: [
            new OA\Property(property: 'quantity_percent', type: 'string', nullable: true),
            new OA\Property(property: 'price_percent', type: 'string', nullable: true),
            new OA\Property(property: 'delivery_days', type: 'integer', nullable: true),
        ]),
        new OA\Property(property: 'note', type: 'string', nullable: true),
    ], type: 'object')),
])]
#[OA\Schema(schema: 'SpAsnRequest', required: ['supplier_ddt_number', 'ship_date', 'lines'], type: 'object', properties: [
    new OA\Property(property: 'purchase_order_id', description: 'Required on creation, not allowed on update', type: 'string', format: 'uuid'),
    new OA\Property(property: 'supplier_ddt_number', type: 'string'),
    new OA\Property(property: 'supplier_ddt_date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'ship_date', type: 'string', format: 'date'),
    new OA\Property(property: 'expected_arrival_date', description: 'Not before the ship date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'carrier_name', type: 'string', nullable: true),
    new OA\Property(property: 'tracking_number', type: 'string', nullable: true),
    new OA\Property(property: 'packages_count', type: 'integer', nullable: true),
    new OA\Property(property: 'gross_weight_kg', type: 'string', nullable: true),
    new OA\Property(property: 'notes', type: 'string', nullable: true),
    new OA\Property(property: 'lines', type: 'array', items: new OA\Items(required: ['purchase_order_line_id', 'quantity_shipped'], properties: [
        new OA\Property(property: 'purchase_order_line_id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'quantity_shipped', type: 'string'),
        new OA\Property(property: 'supplier_lot_number', type: 'string', nullable: true),
        new OA\Property(property: 'production_date', type: 'string', format: 'date', nullable: true),
        new OA\Property(property: 'lot_expiry_date', type: 'string', format: 'date', nullable: true),
        new OA\Property(property: 'notes', type: 'string', nullable: true),
    ], type: 'object')),
    new OA\Property(property: 'logistic_units', type: 'array', items: new OA\Items(required: ['sscc', 'unit_type'], properties: [
        new OA\Property(property: 'sscc', description: '18 digits with the GS1 mod-10 check digit', type: 'string'),
        new OA\Property(property: 'unit_type', type: 'string', enum: ['pallet', 'box']),
        new OA\Property(property: 'gross_weight_kg', type: 'string', nullable: true),
        new OA\Property(property: 'lines', description: 'What is packed in the unit: line_number is the 1-based position in `lines`', type: 'array', items: new OA\Items(properties: [
            new OA\Property(property: 'line_number', type: 'integer'),
            new OA\Property(property: 'quantity', type: 'string'),
        ], type: 'object')),
    ], type: 'object')),
])]
#[OA\Schema(schema: 'SpAsn', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'asn_number', type: 'string'),
    new OA\Property(property: 'status', type: 'string', enum: ['DRAFT', 'SUBMITTED', 'RECEIVING', 'RECEIVED', 'CANCELLED']),
    new OA\Property(property: 'purchase_order_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'supplier_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'supplier_ddt_number', type: 'string'),
    new OA\Property(property: 'supplier_ddt_date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'ship_date', type: 'string', format: 'date'),
    new OA\Property(property: 'expected_arrival_date', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'carrier_name', type: 'string', nullable: true),
    new OA\Property(property: 'tracking_number', type: 'string', nullable: true),
    new OA\Property(property: 'packages_count', type: 'integer', nullable: true),
    new OA\Property(property: 'gross_weight_kg', type: 'string', nullable: true),
    new OA\Property(property: 'can_edit', type: 'boolean'),
    new OA\Property(property: 'can_submit', type: 'boolean'),
    new OA\Property(property: 'can_cancel', type: 'boolean'),
    new OA\Property(property: 'lines', type: 'array', items: new OA\Items(type: 'object')),
    new OA\Property(property: 'logistic_units', type: 'array', items: new OA\Items(type: 'object')),
])]
#[OA\Schema(schema: 'SpAsnReceivingPrefill', type: 'object', properties: [
    new OA\Property(property: 'asn', type: 'object'),
    new OA\Property(property: 'purchase_order', type: 'object'),
    new OA\Property(property: 'receivable', type: 'boolean'),
    new OA\Property(property: 'logistic_unit', type: 'object', nullable: true),
    new OA\Property(property: 'logistic_units', type: 'array', items: new OA\Items(type: 'object')),
    new OA\Property(property: 'lines', type: 'array', items: new OA\Items(type: 'object')),
    new OA\Property(property: 'receipt', description: 'Payload of a goods receipt on the purchase order (purchase_order_id, supplier_delivery_note_ref, lines with purchase_order_line_id, quantity_received, lot_number, expiration_date)', type: 'object'),
])]
#[OA\Schema(schema: 'SpOrderAttachment', type: 'object', properties: [
    new OA\Property(property: 'id', description: 'Share identifier (used to download)', type: 'string', format: 'uuid'),
    new OA\Property(property: 'purchase_order_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'purchase_order_line_id', type: 'string', format: 'uuid', nullable: true),
    new OA\Property(property: 'kind', type: 'string', enum: ['drawing', 'specification', 'certificate', 'other']),
    new OA\Property(property: 'title', type: 'string', nullable: true),
    new OA\Property(property: 'file_name', type: 'string'),
    new OA\Property(property: 'mime_type', type: 'string'),
    new OA\Property(property: 'size', type: 'integer'),
    new OA\Property(property: 'shared_at', type: 'string', format: 'date-time'),
])]
#[OA\Schema(schema: 'SpOrderAttachmentUploadRequest', required: ['file', 'kind'], type: 'object', properties: [
    new OA\Property(property: 'file', type: 'string', format: 'binary'),
    new OA\Property(property: 'kind', type: 'string', enum: ['drawing', 'specification', 'certificate', 'other']),
    new OA\Property(property: 'title', type: 'string', nullable: true),
    new OA\Property(property: 'purchase_order_line_id', type: 'string', format: 'uuid', nullable: true),
])]
#[OA\Schema(schema: 'SpOrderAttachmentShareRequest', required: ['attachment_id', 'kind'], type: 'object', properties: [
    new OA\Property(property: 'attachment_id', description: 'Attachment already on the purchase order', type: 'string', format: 'uuid'),
    new OA\Property(property: 'kind', type: 'string', enum: ['drawing', 'specification', 'certificate', 'other']),
    new OA\Property(property: 'title', type: 'string', nullable: true),
    new OA\Property(property: 'purchase_order_line_id', type: 'string', format: 'uuid', nullable: true),
])]
final class OrderCollaborationOpenApi {}
