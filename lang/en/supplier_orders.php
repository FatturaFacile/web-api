<?php

declare(strict_types=1);

return [
    'errors' => [
        'order_status_not_allowed' => 'Changes cannot be proposed on an order in status :status.',
        'order_not_receivable' => 'A shipping notice cannot be made for an order in status :status.',
        'order_already_confirmed' => 'This order is already confirmed.',
        'order_not_confirmable' => 'An order in status :status cannot be confirmed.',
        'confirm_blocked_by_proposal' => 'The order cannot be confirmed as it is while a change proposal is waiting for a decision.',
        'proposal_already_open' => 'A change proposal for this order is already waiting for a decision.',
        'proposal_no_changes' => 'The proposal does not change any quantity, price or date.',
        'proposal_line_not_in_order' => 'Line :line does not belong to this order.',
        'proposal_line_duplicate' => 'Line :line appears more than once in the proposal.',
        'proposal_invalid_quantity' => 'Line :line: the proposed quantity must be greater than zero.',
        'proposal_quantity_below_received' => 'Line :line: the quantity cannot be lower than the :received already received.',
        'proposal_date_in_past' => 'Line :line: the proposed delivery date is in the past.',
        'proposal_not_pending' => 'The proposal is no longer waiting for a decision (status :status).',
        'proposal_stale' => 'The order lines changed after the proposal was sent: reject it and ask the supplier for a new one.',
        'contract_exceeded' => 'The change exceeds the remaining amount of the framework agreement.',
        'asn_not_editable' => 'Only a draft shipping notice can be edited (status :status).',
        'asn_not_cancellable' => 'A shipping notice in status :status can no longer be cancelled.',
        'asn_not_submittable' => 'Only a draft shipping notice can be submitted (status :status).',
        'asn_no_lines' => 'The shipping notice has no lines.',
        'asn_line_not_in_order' => 'Line :line does not belong to the order of the shipping notice.',
        'asn_invalid_quantity' => 'Line :line: the quantity must be greater than zero.',
        'asn_quantity_exceeds_open' => 'Order line :line: the shipped quantity :quantity exceeds the quantity still open (:allowed).',
        'asn_lot_required' => 'Line :line: the item is lot tracked, the supplier lot number is required.',
        'asn_expiry_required' => 'Line :line: the item has a shelf life, the lot expiry date is required.',
        'asn_expiry_before_production' => 'Line :line: the expiry date is before the production date.',
        'asn_expiry_in_past' => 'Line :line: the lot expiry date is in the past.',
        'asn_ddt_duplicate' => 'The delivery note :ddt was already used on another shipping notice of this supplier.',
        'asn_sscc_invalid' => 'The SSCC :sscc is not valid: it must be 18 digits with a correct GS1 check digit.',
        'asn_sscc_duplicate' => 'The SSCC :sscc is already in use.',
        'asn_unit_line_unknown' => 'The logistic unit :sscc refers to line :line, which does not exist.',
        'asn_unit_quantity_exceeds_line' => 'Line :line: the quantity packed in logistic units exceeds the shipped quantity.',
        'asn_not_receivable' => 'A shipping notice in status :status cannot be received.',
        'asn_receipt_not_matching' => 'The goods receipt does not match this shipping notice.',
        'asn_not_found' => 'No shipping notice matches this code.',
        'asn_sscc_not_on_notice' => 'The SSCC :sscc is not part of this shipping notice.',
        'attachment_not_on_order' => 'The file is not attached to this order.',
        'attachment_line_not_in_order' => 'The order line does not belong to this order.',
        'attachment_file_missing' => 'The file is no longer available.',
    ],

    'validation' => [
        'quantity_positive' => 'The quantity must be greater than zero.',
        'quantity_decimals' => 'The quantity can have at most 4 decimals.',
        'price_not_negative' => 'The price cannot be negative.',
        'price_decimals' => 'The price can have at most 4 decimals.',
        'date_not_past' => 'The date cannot be in the past.',
        'date_format' => 'Use the format YYYY-MM-DD.',
        'lines_required' => 'Add at least one line.',
        'reason_required' => 'Give a reason for the rejection.',
        'arrival_after_ship' => 'The expected arrival cannot be before the shipping date.',
        'file_not_allowed' => 'The file type is not allowed or the file is larger than 20 MB.',
    ],

    'notification' => [
        'proposal_submitted' => [
            'subject' => 'Change proposal on order :order',
            'body' => ':supplier proposes changes to :lines line(s) of order :order. Review and decide in the supplier portal.',
        ],
        'proposal_decided' => [
            'approved' => [
                'subject' => 'Change approved on order :order',
                'body' => 'Your change proposal on order :order was approved and the order has been updated.',
            ],
            'rejected' => [
                'subject' => 'Change rejected on order :order',
                'body' => 'Your change proposal on order :order was rejected. The order stays as it was.',
            ],
            'reason' => 'Reason: :reason',
        ],
        'asn_submitted' => [
            'subject' => 'Shipping notice :asn for order :order',
            'body' => ':supplier announced a shipment for order :order (shipping notice :asn, delivery note :ddt, expected arrival :date).',
        ],
    ],
];
