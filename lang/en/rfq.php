<?php

declare(strict_types=1);

return [
    'mail' => [
        'invitation_subject' => 'Request for Quotation :number — :title',
        'invitation_greeting' => 'Hello :supplier,',
        'invitation_intro' => ':buyer has invited you to submit a quotation for Request for Quotation :number (:title).',
        'invitation_deadline' => 'Submission deadline: :deadline (UTC).',
        'invitation_cta' => 'Open Bidding Portal',
        'invitation_outro' => 'This secure link is personal to your company and expires automatically at the submission deadline.',

        'deadline_extended_subject' => 'Deadline Extended: RFQ :number — :title',
        'deadline_extended_body' => 'The submission deadline for RFQ :number (:title) issued by :buyer has been extended to :deadline (UTC).',

        'award_subject' => 'Award Notification: RFQ :number — :title',
        'award_greeting' => 'Congratulations :supplier,',
        'award_body_full' => ':buyer has awarded you the full contract for RFQ :number (:title).',
        'award_body_partial' => ':buyer has awarded you selected line items under RFQ :number (:title).',
        'award_po_numbers' => 'Generated Purchase Order(s): :orders',

        'regret_subject' => 'Outcome Notification: RFQ :number — :title',
        'regret_greeting' => 'Dear :supplier,',
        'regret_body' => 'Thank you for participating in RFQ :number (:title) issued by :buyer. After careful evaluation, this tender has been awarded to another vendor. We appreciate your effort and look forward to future opportunities.',

        'cancelled_subject' => 'Cancellation Notice: RFQ :number — :title',
        'cancelled_body' => 'Please note that Request for Quotation :number (:title) issued by :buyer has been cancelled.',
        'cancelled_reason' => 'Reason: :reason',
    ],

    'errors' => [
        'status_not_awardable' => 'An RFQ in status :status cannot be awarded.',
        'sealed_until_deadline' => 'Bids are sealed until the submission deadline has passed.',
        'bid_not_submitted' => 'The selected supplier bid does not belong to this RFQ or was not submitted.',
        'bid_without_quoted_lines' => 'The winning bid contains no quoted line items.',
        'split_requires_allocation' => 'Split award requires at least one line allocation.',
        'duplicate_split_line' => 'Duplicate RFQ line :line in split award allocation.',
        'line_not_in_rfq' => 'RFQ line :line does not belong to this RFQ.',
        'bid_line_not_submitted' => 'Bid line :line does not belong to a submitted bid of this RFQ.',
        'bid_line_mismatch' => 'Bid line does not match the specified RFQ line.',
        'no_bid_line_award' => 'Cannot award a line marked as No Bid.',
        'bid_expired' => 'The selected supplier bid has expired and cannot be awarded.',
        'status_not_cancellable' => 'An RFQ in status :status cannot be cancelled.',
        'no_open_requisition_lines' => 'Selected requisitions have no open unquoted lines remaining.',
        'lines_required' => 'A request for quotation needs at least one line.',
        'decline_rfq_closed' => 'This RFQ can no longer be declined.',
        'decline_invitation_closed' => 'This invitation can no longer be declined.',
        'status_cannot_extend' => 'An RFQ in status :status cannot extend its deadline.',
        'new_deadline_not_future' => 'The new submission deadline must be in the future.',
        'new_deadline_not_later' => 'The new submission deadline must be later than the current deadline.',
        'status_not_publishable' => 'An RFQ in status :status cannot be published.',
        'publish_lines_required' => 'At least one line item is required before publishing an RFQ.',
        'publish_suppliers_required' => 'At least one qualified supplier must be invited before publishing an RFQ.',
        'publish_deadline_future' => 'The submission deadline must be in the future.',
        'invited_supplier_missing' => 'Invited supplier record is missing.',
        'rfq_not_found' => 'RFQ record not found for invitation.',
        'not_open_for_bidding' => 'This RFQ is no longer open for bidding.',
        'submission_deadline_passed' => 'The submission deadline for this RFQ has passed.',
        'invitation_not_eligible' => 'This supplier invitation is no longer eligible to submit bids.',
        'bid_revert_forbidden' => 'A submitted bid cannot be reverted to draft; submit a revision instead.',
        'bid_line_foreign' => 'Bid line :index references a line not belonging to this RFQ.',
        'bid_line_duplicate' => 'Duplicate RFQ line :line in bid payload.',
        'unit_price_required' => 'A valid non-negative unit price is required for quoted lines.',
        'bid_requires_quoted_line' => 'At least one line must be quoted to submit a bid. Use decline if you cannot bid.',
        'bidding_window_closed' => 'The RFQ bidding window has closed.',
        'status_not_updatable' => 'An RFQ in status :status cannot be updated.',
        'suppliers_required' => 'At least one qualified supplier must be selected.',
        'requisition_not_found' => 'Purchase requisition :id was not found in this tenant.',
        'requisition_not_approved' => 'Purchase requisition :number must be approved before creating an RFQ.',
        'requisition_line_exhausted' => 'Requisition line :line has no remaining unquoted quantity.',
        'requisition_line_foreign' => 'Requisition line :id does not belong to the selected approved requisitions.',
        'source_line_not_found' => 'Source requisition line :id was not found.',
        'quantity_exceeds_remaining' => 'Quoted quantity exceeds remaining unquoted quantity for requisition line \':line\'.',
    ],

    'evaluation_weights' => [
        'range' => 'Each evaluation weight must be between 0 and 100.',
        'sum' => 'Evaluation weights (price, lead time, supplier rating, payment terms) must sum to 100.',
    ],

    'notifications' => [
        'invitation_title' => 'New request for quotation :number',
        'invitation_body' => ':buyer has invited you to quote on :number (:title). Submission deadline: :deadline (UTC).',
    ],
];
