<?php

declare(strict_types=1);

namespace Modules\Associations\OpenApi;

use OpenApi\Attributes as OA;

/**
 * Request and response payloads of the non-profit area (Mod 107): restricted funds, annual fee campaigns, donor certificates, the FER 21 accounts, the dashboard.
 */
#[OA\Schema(schema: 'AssociationFundProjectRequest', required: ['code', 'name', 'fund_type'], properties: [
    new OA\Property(property: 'code', type: 'string', example: 'BUILDING'),
    new OA\Property(property: 'name', type: 'string'),
    new OA\Property(property: 'description', type: 'string', nullable: true),
    new OA\Property(property: 'fund_type', type: 'string', enum: ['unrestricted', 'temporarily_restricted', 'board_designated']),
    new OA\Property(property: 'target_amount', type: 'string', nullable: true, example: '50000.00'),
    new OA\Property(property: 'starts_on', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'ends_on', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'is_active', type: 'boolean'),
], type: 'object')]
#[OA\Schema(schema: 'AssociationFundMovementRequest', required: ['direction', 'amount', 'moved_on', 'description'], properties: [
    new OA\Property(property: 'direction', type: 'string', enum: ['inflow', 'outflow']),
    new OA\Property(property: 'amount', type: 'string', example: '250.00'),
    new OA\Property(property: 'moved_on', type: 'string', format: 'date'),
    new OA\Property(property: 'description', type: 'string'),
], type: 'object')]
#[OA\Schema(schema: 'AssociationFundBalances', properties: [
    new OA\Property(property: 'funds', type: 'array', items: new OA\Items(properties: [
        new OA\Property(property: 'id', type: 'string', format: 'uuid', nullable: true, description: 'Null for the unrestricted fund'),
        new OA\Property(property: 'code', type: 'string'),
        new OA\Property(property: 'name', type: 'string', nullable: true),
        new OA\Property(property: 'fund_type', type: 'string'),
        new OA\Property(property: 'income', type: 'string'),
        new OA\Property(property: 'released', type: 'string'),
        new OA\Property(property: 'balance', type: 'string'),
        new OA\Property(property: 'target_amount', type: 'string', nullable: true),
        new OA\Property(property: 'progress_percent', type: 'number', nullable: true),
    ], type: 'object')),
    new OA\Property(property: 'totals', properties: [
        new OA\Property(property: 'restricted', type: 'string'),
        new OA\Property(property: 'unrestricted', type: 'string'),
        new OA\Property(property: 'total', type: 'string'),
    ], type: 'object'),
], type: 'object')]
#[OA\Schema(schema: 'AssociationFeeCampaignPreviewRequest', required: ['fiscal_year', 'due_date'], properties: [
    new OA\Property(property: 'fiscal_year', type: 'integer', example: 2027),
    new OA\Property(property: 'due_date', type: 'string', format: 'date'),
    new OA\Property(property: 'membership_type_ids', type: 'array', items: new OA\Items(type: 'string', format: 'uuid'), nullable: true),
], type: 'object')]
#[OA\Schema(schema: 'AssociationFeeCampaignRequest', required: ['fiscal_year', 'campaign_name', 'billing_date', 'due_date'], properties: [
    new OA\Property(property: 'fiscal_year', type: 'integer', example: 2027),
    new OA\Property(property: 'campaign_name', type: 'string'),
    new OA\Property(property: 'billing_date', type: 'string', format: 'date'),
    new OA\Property(property: 'due_date', type: 'string', format: 'date'),
    new OA\Property(property: 'payment_channel', description: 'Switzerland: swiss_qr_bill or manual. Italy: sepa_sdd, fattura_pa, stripe or manual', type: 'string', enum: ['swiss_qr_bill', 'sepa_sdd', 'fattura_pa', 'stripe', 'manual'], nullable: true),
    new OA\Property(property: 'include_open_amount_donation_slip', description: 'Switzerland only: a second QR-bill without an amount for a voluntary donation', type: 'boolean'),
    new OA\Property(property: 'membership_type_ids', type: 'array', items: new OA\Items(type: 'string', format: 'uuid'), nullable: true),
], type: 'object')]
#[OA\Schema(schema: 'AssociationFeeCampaignPreview', properties: [
    new OA\Property(property: 'data', type: 'array', items: new OA\Items(properties: [
        new OA\Property(property: 'member_id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'member_name', type: 'string'),
        new OA\Property(property: 'membership_type', type: 'string'),
        new OA\Property(property: 'position', type: 'integer', nullable: true, description: 'Position in the household'),
        new OA\Property(property: 'base_amount', type: 'string'),
        new OA\Property(property: 'discount_percentage', type: 'string'),
        new OA\Property(property: 'discount_amount', type: 'string'),
        new OA\Property(property: 'final_amount', type: 'string'),
        new OA\Property(property: 'status', type: 'string', enum: ['pending', 'waived']),
        new OA\Property(property: 'waive_reason', type: 'string', nullable: true, enum: ['honorary', 'no_fee']),
    ], type: 'object')),
    new OA\Property(property: 'meta', properties: [
        new OA\Property(property: 'members', type: 'integer'),
        new OA\Property(property: 'total', type: 'string'),
    ], type: 'object'),
], type: 'object')]
#[OA\Schema(schema: 'AssociationFeeCampaignSummary', properties: [
    new OA\Property(property: 'campaign', type: 'object', additionalProperties: true),
    new OA\Property(property: 'items_by_status', type: 'object', additionalProperties: new OA\AdditionalProperties(type: 'integer')),
    new OA\Property(property: 'progress_percent', type: 'integer'),
    new OA\Property(property: 'collection_rate', type: 'number'),
], type: 'object')]
#[OA\Schema(schema: 'AssociationGenerateCertificatesRequest', required: ['year'], properties: [
    new OA\Property(property: 'year', type: 'integer', example: 2027),
    new OA\Property(property: 'donor_ids', type: 'array', items: new OA\Items(type: 'string', format: 'uuid'), nullable: true),
    new OA\Property(property: 'issued_on', type: 'string', format: 'date'),
], type: 'object')]
#[OA\Schema(schema: 'AssociationDonorCertificatePreview', properties: [
    new OA\Property(property: 'data', type: 'array', items: new OA\Items(properties: [
        new OA\Property(property: 'donor_id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'donor_name', type: 'string'),
        new OA\Property(property: 'donations_count', type: 'integer'),
        new OA\Property(property: 'total_deductible_amount', type: 'string'),
        new OA\Property(property: 'total_non_deductible_amount', type: 'string'),
        new OA\Property(property: 'can_issue', type: 'boolean'),
        new OA\Property(property: 'missing_tax_code', type: 'boolean'),
        new OA\Property(property: 'non_deductible_reasons', type: 'array', items: new OA\Items(type: 'string')),
    ], type: 'object')),
], type: 'object')]
#[OA\Schema(schema: 'AssociationMemberHouseholdRequest', properties: [
    new OA\Property(property: 'family_id', type: 'string', format: 'uuid', nullable: true),
    new OA\Property(property: 'is_household_head', type: 'boolean'),
    new OA\Property(property: 'voting_rights', description: 'Null follows the membership type', type: 'boolean', nullable: true),
], type: 'object')]
#[OA\Schema(schema: 'AssociationNonProfitDefaultsRequest', properties: [
    new OA\Property(property: 'amounts', description: 'Annual fee by category code: ACTIVE, YOUTH, HONORARY, FAMILY, CORPORATE_SPONSOR', type: 'object', additionalProperties: new OA\AdditionalProperties(type: 'string')),
    new OA\Property(property: 'family_discount_percentage', type: 'number', nullable: true),
    new OA\Property(property: 'fund_templates', type: 'boolean'),
], type: 'object')]
#[OA\Schema(schema: 'AssociationNonProfitDefaults', properties: [
    new OA\Property(property: 'membership_types', type: 'integer'),
    new OA\Property(property: 'fee_plans', type: 'integer'),
    new OA\Property(property: 'family_discount', type: 'boolean'),
    new OA\Property(property: 'funds', type: 'integer'),
], type: 'object')]
#[OA\Schema(schema: 'AssociationNonProfitDashboard', properties: [
    new OA\Property(property: 'year', type: 'integer'),
    new OA\Property(property: 'jurisdiction', type: 'string', enum: ['CH', 'IT']),
    new OA\Property(property: 'currency', type: 'string'),
    new OA\Property(property: 'members', properties: [new OA\Property(property: 'active', type: 'integer'), new OA\Property(property: 'voting', type: 'integer')], type: 'object'),
    new OA\Property(property: 'dues', properties: [new OA\Property(property: 'billed', type: 'string'), new OA\Property(property: 'collected', type: 'string'), new OA\Property(property: 'campaigns', type: 'integer')], type: 'object'),
    new OA\Property(property: 'funds', properties: [new OA\Property(property: 'restricted', type: 'string'), new OA\Property(property: 'unrestricted', type: 'string'), new OA\Property(property: 'total', type: 'string')], type: 'object'),
    new OA\Property(property: 'donations', properties: [new OA\Property(property: 'deductible', type: 'string'), new OA\Property(property: 'non_deductible', type: 'string'), new OA\Property(property: 'count', type: 'integer')], type: 'object'),
], type: 'object')]
#[OA\Schema(schema: 'AssociationFer21Statement', properties: [
    new OA\Property(property: 'year', type: 'integer'),
    new OA\Property(property: 'currency', type: 'string'),
    new OA\Property(property: 'balance_sheet', type: 'object', additionalProperties: true),
    new OA\Property(property: 'operating_statement', type: 'object', additionalProperties: true),
    new OA\Property(property: 'capital_changes', type: 'object', additionalProperties: true),
    new OA\Property(property: 'checks', type: 'object', additionalProperties: true),
], type: 'object')]
final class NonProfitOpenApiSchemas {}
