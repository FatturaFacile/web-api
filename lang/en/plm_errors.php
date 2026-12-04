<?php

declare(strict_types=1);

return [
    'order' => [
        'approvers_required' => 'Add at least one approver before submitting.',
        'affected_required' => 'Add at least one affected item or bill of material before submitting.',
        'not_in_review' => 'The change order is not in review.',
        'cannot_cancel' => 'Only a draft, in review or approved change order can be cancelled.',
        'not_approved' => 'Only an approved change order can be implemented.',
        'not_draft' => 'Only a draft change order can be changed.',
        'code_taken' => 'The code :code is already used by another change order.',
        'already_implemented' => 'This engineering change order has already been implemented as an ECN.',
        'department_approvals_required' => 'All four electronic sign-offs (Engineering, Quality, Purchasing, Production) are required.',
        'invalid_stage_transition' => 'Invalid ECR/ECO/ECN workflow stage transition.',
    ],
    'approval' => [
        'not_your_turn' => 'It is not your turn to decide this change order.',
        'reject_comment_required' => 'A rejection needs a comment.',
    ],
    'revision' => [
        'exists' => 'The revision :revision already exists for this item.',
        'change_order_required' => 'The item already has a released revision: release the new one by implementing a change order.',
        'not_released' => 'Only a released revision can be made obsolete.',
        'not_draft' => 'Only a draft revision can be changed or released.',
        'invalid_initial_state' => 'A new revision cannot be created directly as released or obsolete.',
        'invalid_transition' => 'Invalid revision lifecycle state transition.',
    ],
    'cad' => [
        'empty_payload' => 'The CAD payload is empty.',
        'no_valid_parts' => 'No valid parts were found in the CAD export.',
        'invalid_xml' => 'The CAD XML payload is invalid.',
    ],
    'diff' => [
        'boms_required' => 'Select two valid revisions or BOMs to compare.',
    ],
    'document' => [
        'revision_item_mismatch' => 'The revision belongs to another item.',
        'code_taken' => 'The document code :code is already used.',
        'revision_locked' => 'The revision is released or obsolete: documents bound to it are frozen. Create a new revision through a change order.',
        'in_review' => 'The document is in review: wait for the decision before adding a file.',
        'approved_cannot_delete' => 'An approved document cannot be deleted: make it obsolete instead.',
        'not_draft' => 'Only a draft document with at least one file can be submitted.',
        'not_in_review' => 'The document is not in review.',
        'not_approved' => 'Only an approved document can be made obsolete.',
        'obsolete' => 'The document is obsolete and cannot be changed.',
        'pending_approval' => 'These documents of the revision are not approved yet: :codes.',
        'checksum_mismatch' => 'The stored file does not match its checksum: it may have been altered.',
        'extension_not_allowed' => 'The file type ".:extension" is not allowed.',
        'identical_file' => 'The file is identical to the current version.',
    ],
];
