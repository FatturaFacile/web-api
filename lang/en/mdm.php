<?php

declare(strict_types=1);

return [
    'messages' => [
        'lookup_done' => 'Registry search completed.',
        'duplicates_checked' => 'Duplicate check completed.',
        'preview_loaded' => 'Merge preview loaded.',
        'merged' => 'The partners were merged.',
        'listed' => 'List retrieved successfully.',
        'candidate_resolved' => 'The decision was recorded.',
        'batch_queued' => 'The enrichment and duplicate scan was queued.',
    ],
    'errors' => [
        'title' => 'Master data rule violated',
        'detect_needs_a_key' => 'Enter at least a name, a VAT number, a tax code, an IBAN, an email or a phone number.',
        'partner_not_found' => 'One of the partners does not exist, belongs to another company or was already merged.',
        'candidate_not_found' => 'Duplicate candidate not found.',
        'candidate_already_resolved' => 'This candidate was already resolved.',
        'candidate_not_mergeable' => 'This candidate has no second stored partner, so it cannot be merged.',
        'resolution_action_invalid' => 'Choose Merge, KeepBoth or Discard.',
        'merge_nothing_to_absorb' => 'Choose at least one partner to merge into the survivor.',
        'merge_into_itself' => 'A partner cannot be merged into itself.',
        'merge_survivor_not_in_candidate' => 'The survivor must be one of the two partners of the candidate.',
        'merge_field_not_mergeable' => 'The field :field cannot be chosen in a merge.',
        'merge_resolution_source_invalid' => 'The value of the field :field must come from one of the partners being merged.',
        'merge_reference_blocked' => 'The partners cannot be merged: a reference cannot be moved (:detail).',
    ],
];
