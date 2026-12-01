<?php

declare(strict_types=1);

namespace Modules\Contracts\OpenApi;

use OpenApi\Attributes as OA;

#[OA\Schema(
    schema: 'ClmContractResource',
    type: 'object',
    properties: [
        new OA\Property(property: 'id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'contract_number', type: 'string'),
        new OA\Property(property: 'title', type: 'string'),
        new OA\Property(property: 'counterparty_type', type: 'string'),
        new OA\Property(property: 'category', type: 'string'),
        new OA\Property(property: 'status', type: 'string'),
        new OA\Property(property: 'effective_date', type: 'string', format: 'date'),
        new OA\Property(property: 'initial_end_date', type: 'string', format: 'date', nullable: true),
        new OA\Property(property: 'last_valid_cancellation_date', type: 'string', format: 'date', nullable: true),
        new OA\Property(property: 'total_contract_value', type: 'string'),
        new OA\Property(property: 'currency', type: 'string'),
        new OA\Property(property: 'requires_double_signature_art_1341', type: 'boolean'),
        new OA\Property(property: 'governing_law', type: 'string'),
    ]
)]
#[OA\Schema(schema: 'ClmObligationResource', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'contract_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'title', type: 'string'),
    new OA\Property(property: 'obligation_type', type: 'string'),
    new OA\Property(property: 'due_date', type: 'string', format: 'date'),
    new OA\Property(property: 'status', type: 'string'),
])]
#[OA\Schema(schema: 'ClmClauseTemplateResource', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'code', type: 'string'),
    new OA\Property(property: 'category', type: 'string'),
    new OA\Property(property: 'title', type: 'string'),
    new OA\Property(property: 'body', type: 'string'),
    new OA\Property(property: 'is_onerous_art_1341', type: 'boolean'),
    new OA\Property(property: 'governing_law', type: 'string'),
])]
#[OA\Schema(schema: 'ClmVersionResource', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'version_number', type: 'integer'),
    new OA\Property(property: 'change_summary', type: 'string'),
    new OA\Property(property: 'content_hash', type: 'string'),
])]
#[OA\Schema(schema: 'ClmLinkedRecordResource', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'module_code', type: 'string'),
    new OA\Property(property: 'linked_entity_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'committed_amount', type: 'string'),
    new OA\Property(property: 'consumed_amount', type: 'string'),
])]
#[OA\Schema(schema: 'ClmSignatureWorkflowResource', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'status', type: 'string'),
    new OA\Property(property: 'jurisdiction', type: 'string'),
    new OA\Property(property: 'requires_double_signature_art_1341', type: 'boolean'),
])]
final class ClmSchemas {}
