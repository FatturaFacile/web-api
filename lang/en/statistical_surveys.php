<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'List retrieved successfully.',
        'loaded' => 'Data retrieved successfully.',
        'obligation_saved' => 'The survey obligation was saved.',
        'obligation_deleted' => 'The survey obligation was deleted.',
        'calendar_seeded' => 'The statutory calendar was generated.',
        'run_compiled' => 'The survey was compiled and checked.',
        'field_overridden' => 'The figure was overridden and the checks were repeated.',
        'override_cleared' => 'The override was removed and the checks were repeated.',
        'receipt_saved' => 'The submission receipt was recorded.',
        'rule_saved' => 'The mapping rule was saved.',
        'rule_deleted' => 'The mapping rule was deleted.',
    ],
    'errors' => [
        'obligation_not_found' => 'Survey obligation not found.',
        'run_not_found' => 'Declaration run not found.',
        'field_not_found' => 'Questionnaire field not found.',
        'rule_not_found' => 'Mapping rule not found.',
        'obligation_frozen' => 'The obligation is already submitted and can no longer be changed.',
        'wrong_authority' => 'This obligation belongs to another statistical authority (:authority).',
        'invalid_export_format' => 'The export format :format is not available for this survey.',
        'survey_authority_mismatch' => 'The survey :survey does not belong to the selected authority.',
        'invalid_reference_period' => 'The reference period :period does not match the periodicity of the survey.',
        'biennial_even_year_required' => 'This survey is collected in even years only (:year).',
        'duplicate_obligation' => 'The obligation :survey for :period already exists.',
        'override_reason_required' => 'A reason is mandatory for a manual override.',
        'export_blocked' => 'The official file cannot be generated while an ERROR level plausibility check fails.',
        'export_required' => 'Generate the official file before registering the submission.',
        'run_not_latest' => 'Only the latest declaration run can be submitted.',
        'rule_read_only' => 'The system default mapping rules are read-only: create a company rule for the field.',
        'rule_exists' => 'A company rule for the field :field already exists.',
        'field_not_mappable' => 'The field :field is a computed total and cannot be mapped.',
    ],
];
