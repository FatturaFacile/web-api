<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'List retrieved successfully.',
        'loaded' => 'Data retrieved successfully.',
        'policy_saved' => 'The AI governance policy was saved.',
        'routing_saved' => 'The routing rule was saved.',
        'routing_deleted' => 'The routing rule was removed.',
        'routing_tested' => 'The connection test was completed.',
        'budget_saved' => 'The budget was saved.',
        'budget_deleted' => 'The budget was removed.',
        'opt_out_saved' => 'The opt-out was registered and is effective immediately.',
        'opt_out_revoked' => 'The opt-out was revoked.',
        'hitl_approved' => 'The AI result was approved.',
        'hitl_rejected' => 'The AI result was rejected.',
        'redaction_tested' => 'The redaction preview was generated. No model was called.',
        'chain_verified' => 'The hash chain of the register was verified.',
        'exported' => 'The register was exported.',
    ],
    'errors' => [
        'no_sovereign_route' => ['title' => 'No compliant AI route', 'detail' => 'No active route satisfies the sovereignty rules of the data class :class. The request was blocked.'],
        'budget_exceeded' => ['title' => 'AI budget exhausted', 'detail' => 'The hard capped :level budget for this month is used up.'],
        'ai_disabled' => ['title' => 'AI processing disabled', 'detail' => 'The company switched the AI processing off.'],
        'opted_out' => ['title' => 'AI processing objected to', 'detail' => 'A :subject involved in this request objected to the AI processing.'],
        'provider_unavailable' => ['title' => 'AI provider unavailable', 'detail' => 'The model provider :provider did not answer. Try again later.'],
        'audit_immutable' => ['title' => 'Register is append only', 'detail' => 'Records of the AI transparency register cannot be changed or removed.'],
        'cloud_provider_not_local' => ['title' => 'Invalid route', 'detail' => 'A cloud provider cannot be marked as running on company infrastructure.'],
        'unsafe_primary_route' => ['title' => 'Route not allowed', 'detail' => 'The primary route would send :class data outside a sovereign deployment (on-premise, or CH/EU with zero data retention).'],
        'unsafe_fallback_route' => ['title' => 'Fallback not allowed', 'detail' => 'The fallback route would send :class data outside a sovereign deployment (on-premise, or CH/EU with zero data retention).'],
        'subject_not_found' => ['title' => 'Subject not found', 'detail' => 'The :subject does not exist in this company.'],
        'hitl_not_pending' => ['title' => 'Review already decided', 'detail' => 'This AI result is not waiting for a human decision.'],
        'hitl_notes_required' => ['title' => 'Notes required', 'detail' => 'Explain why the AI result is rejected.'],
        'hitl_required' => ['title' => 'Human approval required', 'detail' => 'The AI result must be approved by a reviewer before it changes any data.'],
    ],
];
