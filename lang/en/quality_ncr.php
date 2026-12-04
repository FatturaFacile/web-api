<?php

declare(strict_types=1);

return [
    'follow_up_title' => 'Follow-up: :title',
    'errors' => [
        'transition_not_allowed' => 'A non-conformity in :from cannot move to :to.',
        'containment_missing' => 'Enter the containment type or action before completing it.',
        'actions_not_implemented' => 'Actions must be completed before verification: :numbers.',
        'verification_date_required' => 'Enter the date or the delay of the effectiveness check.',
        'analysis_other_nonconformity' => 'The analysis does not belong to this non-conformity.',
        'root_cause_required' => 'Enter the root cause to conclude the analysis.',
        'analysis_in_use' => 'The analysis is referenced by a CAPA action and cannot be deleted.',
        'upload_failed' => 'The file could not be saved.',
        'ishikawa_category' => 'Allowed categories are: man, machine, method, material, measurement, environment.',
    ],
    'report' => [
        'number' => 'Number', 'source' => 'Source', 'severity' => 'Severity', 'priority' => 'Priority', 'status' => 'Status',
        'detected_at' => 'Detected on', 'due_date' => 'Due date', 'department' => 'Department', 'lot_number' => 'Lot',
        'affected_quantity' => 'Affected quantity', 'non_quality_cost' => 'Cost of non-quality',
        'containment' => 'Containment', 'containment_type' => 'Containment type', 'blocked_quantity' => 'Blocked quantity',
        'containment_action' => 'Immediate action', 'containment_completed_at' => 'Containment completed', 'root_cause' => 'Root cause',
        'analyses' => 'Root cause analyses', 'none' => 'None', 'actions' => 'Corrective and preventive actions', 'type' => 'Type',
        'title' => 'Title', 'due' => 'Due', 'check_due' => 'Check by', 'result' => 'Result', 'evidence' => 'Evidence', 'timeline' => 'History',
    ],
    'enums' => [
        'source' => ['supplier' => 'Supplier', 'customer_complaint' => 'Customer complaint', 'internal' => 'Internal', 'audit' => 'Audit', 'manufacturing' => 'Manufacturing'],
        'severity' => ['minor' => 'Minor', 'major' => 'Major', 'critical' => 'Critical'],
        'priority' => ['low' => 'Low', 'medium' => 'Medium', 'high' => 'High', 'urgent' => 'Urgent'],
        'status' => ['open' => 'Open', 'investigating' => 'Investigating', 'containment' => 'Containment', 'rca_in_progress' => 'Root cause analysis', 'capa_in_progress' => 'CAPA in progress', 'verification' => 'Verification', 'closed' => 'Closed', 'cancelled' => 'Cancelled'],
        'containment' => ['quarantine' => 'Quarantine', 'rework' => 'Rework', 'scrap' => 'Scrap', 'sort' => 'Sort', 'return_to_vendor' => 'Return to vendor', 'use_as_is' => 'Use as is'],
        'method' => ['five_whys' => '5 Whys', 'ishikawa' => 'Ishikawa', 'eight_d' => '8D'],
        'category' => ['man' => 'Man', 'machine' => 'Machine', 'method' => 'Method', 'material' => 'Material', 'measurement' => 'Measurement', 'environment' => 'Environment'],
        'capa_type' => ['corrective' => 'Corrective', 'preventive' => 'Preventive'],
        'capa_status' => ['open' => 'Planned', 'in_progress' => 'In progress', 'completed' => 'Implemented', 'verified' => 'Verified effective', 'ineffective' => 'Ineffective', 'cancelled' => 'Cancelled'],
        'event' => ['raised' => 'Raised', 'updated' => 'Updated', 'status_changed' => 'Status change', 'closed' => 'Closed', 'containment_completed' => 'Containment completed', 'evidence_added' => 'Evidence added', 'evidence_removed' => 'Evidence removed', 'rca_opened' => 'Analysis opened', 'rca_updated' => 'Analysis updated', 'rca_concluded' => 'Analysis concluded', 'rca_deleted' => 'Analysis deleted', 'capa_raised' => 'CAPA raised', 'verification_scheduled' => 'Verification scheduled'],
    ],
];
