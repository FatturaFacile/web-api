<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\OpenApi;

use OpenApi\Attributes as OA;

/**
 * Payloads and records of the automated vendor rating endpoints.
 */
#[OA\Schema(schema: 'SpVrKpi', type: 'object', properties: [
    new OA\Property(property: 'key', type: 'string', enum: ['delivery', 'quality', 'price', 'compliance']),
    new OA\Property(property: 'value', description: '0-100, null when the KPI has no data', type: 'string', nullable: true),
    new OA\Property(property: 'weight', description: 'Weight of the profile, percent', type: 'string'),
    new OA\Property(property: 'effective_weight', description: 'Weight after renormalising over the KPIs with data; null without data', type: 'string', nullable: true),
    new OA\Property(property: 'data_available', type: 'boolean'),
    new OA\Property(property: 'sample', description: 'Counts behind the value (lines, receipts, reports, invoice lines...)', type: 'object', additionalProperties: true),
])]
#[OA\Schema(schema: 'SpVrSnapshot', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'supplier_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'period_from', type: 'string', format: 'date'),
    new OA\Property(property: 'period_to', type: 'string', format: 'date'),
    new OA\Property(property: 'trigger', type: 'string', enum: ['EVENT', 'SCHEDULED', 'MANUAL']),
    new OA\Property(property: 'total_score', type: 'string', nullable: true),
    new OA\Property(property: 'tier', type: 'string', enum: ['A', 'B', 'C', 'BLOCKED'], nullable: true),
    new OA\Property(property: 'previous_score', type: 'string', nullable: true),
    new OA\Property(property: 'previous_tier', type: 'string', nullable: true),
    new OA\Property(property: 'score_delta', type: 'string', nullable: true),
    new OA\Property(property: 'is_latest', type: 'boolean'),
    new OA\Property(property: 'kpis', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpVrKpi')),
    new OA\Property(property: 'profile', description: 'Weights, thresholds and window the snapshot was computed with', ref: '#/components/schemas/SpVrProfileValues'),
    new OA\Property(property: 'blocking_reasons', type: 'array', items: new OA\Items(type: 'object', additionalProperties: true)),
    new OA\Property(property: 'computed_at', type: 'string', format: 'date-time'),
])]
#[OA\Schema(schema: 'SpVrProfileValues', type: 'object', properties: [
    new OA\Property(property: 'weights', type: 'object', additionalProperties: new OA\AdditionalProperties(type: 'string')),
    new OA\Property(property: 'thresholds', type: 'object', properties: [
        new OA\Property(property: 'a', type: 'string'),
        new OA\Property(property: 'b', type: 'string'),
        new OA\Property(property: 'c', type: 'string'),
    ]),
    new OA\Property(property: 'window_months', type: 'integer'),
])]
#[OA\Schema(schema: 'SpVrProfile', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'weights', type: 'object', additionalProperties: new OA\AdditionalProperties(type: 'string')),
    new OA\Property(property: 'thresholds', type: 'object', properties: [
        new OA\Property(property: 'a', type: 'string'),
        new OA\Property(property: 'b', type: 'string'),
        new OA\Property(property: 'c', type: 'string'),
    ]),
    new OA\Property(property: 'window_months', type: 'integer'),
    new OA\Property(property: 'updated_by', type: 'string', format: 'uuid', nullable: true),
    new OA\Property(property: 'updated_at', type: 'string', format: 'date-time', nullable: true),
])]
#[OA\Schema(schema: 'SpVrProfileRequest', required: ['weights', 'thresholds'], type: 'object', properties: [
    new OA\Property(property: 'weights', description: 'delivery, quality, price, compliance: percent, exactly 100 in total', type: 'object', additionalProperties: new OA\AdditionalProperties(type: 'number')),
    new OA\Property(property: 'thresholds', description: 'Lower bounds of tiers A, B and C: A > B > C > 0, A at most 100', type: 'object', properties: [
        new OA\Property(property: 'a', type: 'number'),
        new OA\Property(property: 'b', type: 'number'),
        new OA\Property(property: 'c', type: 'number'),
    ]),
    new OA\Property(property: 'window_months', type: 'integer', minimum: 1, maximum: 60),
])]
#[OA\Schema(schema: 'SpVrDashboardRow', type: 'object', properties: [
    new OA\Property(property: 'supplier_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'supplier_code', type: 'string'),
    new OA\Property(property: 'supplier_name', type: 'string'),
    new OA\Property(property: 'supplier_status', type: 'string'),
    new OA\Property(property: 'qualification_status', type: 'string'),
    new OA\Property(property: 'rated', type: 'boolean'),
    new OA\Property(property: 'snapshot_id', type: 'string', format: 'uuid', nullable: true),
    new OA\Property(property: 'tier', type: 'string', enum: ['A', 'B', 'C', 'BLOCKED'], nullable: true),
    new OA\Property(property: 'total_score', type: 'string', nullable: true),
    new OA\Property(property: 'score_delta', type: 'string', nullable: true),
    new OA\Property(property: 'previous_tier', type: 'string', nullable: true),
    new OA\Property(property: 'blocking_issues', type: 'integer'),
    new OA\Property(property: 'computed_at', type: 'string', format: 'date-time', nullable: true),
])]
#[OA\Schema(schema: 'SpVrDistribution', type: 'object', properties: [
    new OA\Property(property: 'A', type: 'integer'),
    new OA\Property(property: 'B', type: 'integer'),
    new OA\Property(property: 'C', type: 'integer'),
    new OA\Property(property: 'BLOCKED', type: 'integer'),
    new OA\Property(property: 'UNRATED', type: 'integer'),
    new OA\Property(property: 'total', type: 'integer'),
])]
#[OA\Schema(schema: 'SpVrTrendPoint', type: 'object', properties: [
    new OA\Property(property: 'snapshot_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'period_to', type: 'string', format: 'date'),
    new OA\Property(property: 'computed_at', type: 'string', format: 'date-time'),
    new OA\Property(property: 'trigger', type: 'string'),
    new OA\Property(property: 'total_score', type: 'string', nullable: true),
    new OA\Property(property: 'tier', type: 'string', nullable: true),
])]
#[OA\Schema(schema: 'SpVrScorecard', type: 'object', properties: [
    new OA\Property(property: 'supplier', type: 'object', additionalProperties: true),
    new OA\Property(property: 'current', ref: '#/components/schemas/SpVrSnapshot', nullable: true),
    new OA\Property(property: 'trend', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpVrTrendPoint')),
    new OA\Property(property: 'profile', ref: '#/components/schemas/SpVrProfileValues'),
])]
#[OA\Schema(schema: 'SpVrHint', type: 'object', properties: [
    new OA\Property(property: 'code', description: 'Translation key VENDOR_RATING.HINT.<code>', type: 'string'),
    new OA\Property(property: 'kpi', type: 'string', nullable: true),
    new OA\Property(property: 'severity', type: 'string', enum: ['info', 'medium', 'high', 'critical']),
    new OA\Property(property: 'params', type: 'object', additionalProperties: true),
    new OA\Property(property: 'message', description: 'Text in the language of the request', type: 'string'),
])]
#[OA\Schema(schema: 'SpVrPortalRating', type: 'object', properties: [
    new OA\Property(property: 'rated', type: 'boolean'),
    new OA\Property(property: 'tier', type: 'string', enum: ['A', 'B', 'C', 'BLOCKED'], nullable: true),
    new OA\Property(property: 'total_score', type: 'string', nullable: true),
    new OA\Property(property: 'previous_tier', type: 'string', nullable: true),
    new OA\Property(property: 'score_delta', type: 'string', nullable: true),
    new OA\Property(property: 'period_from', type: 'string', format: 'date'),
    new OA\Property(property: 'period_to', type: 'string', format: 'date'),
    new OA\Property(property: 'computed_at', type: 'string', format: 'date-time'),
    new OA\Property(property: 'thresholds', type: 'object', additionalProperties: new OA\AdditionalProperties(type: 'string')),
    new OA\Property(property: 'kpis', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpVrKpi')),
    new OA\Property(property: 'blocking_reasons', type: 'array', items: new OA\Items(type: 'object', additionalProperties: true)),
    new OA\Property(property: 'hints', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpVrHint')),
])]
final class VendorRatingOpenApi {}
