<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\OpenApi;

use OpenApi\Attributes as OA;

/**
 * Payloads of the self-billing endpoints of the supplier portal.
 */
#[OA\Tag(name: 'Supplier Portal Self-Billing', description: 'Self-billing (fatturazione per conto del fornitore, Gutschriftsverfahren): agreements with contracted suppliers, billing runs from approved goods receipts or certified work statements, FatturaPA (TD01 or TD20) for Italy and the credit document for Switzerland, with the documents published to the supplier on its portal')]
#[OA\Schema(schema: 'SbAgreementRequest', required: ['supplier_id', 'fiscal_regime', 'source_type', 'frequency', 'effective_from', 'series_prefix', 'currency'], type: 'object', properties: [
    new OA\Property(property: 'supplier_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'agreement_number', description: 'Generated when omitted', type: 'string', nullable: true),
    new OA\Property(property: 'fiscal_regime', type: 'string', enum: ['IT', 'CH']),
    new OA\Property(property: 'document_type', description: 'Required for IT, forbidden for CH', type: 'string', enum: ['TD01', 'TD20'], nullable: true),
    new OA\Property(property: 'source_type', type: 'string', enum: ['RECEIPTS', 'SAL']),
    new OA\Property(property: 'frequency', type: 'string', enum: ['MANUAL', 'WEEKLY', 'MONTHLY', 'QUARTERLY']),
    new OA\Property(property: 'effective_from', type: 'string', format: 'date'),
    new OA\Property(property: 'effective_to', type: 'string', format: 'date', nullable: true),
    new OA\Property(property: 'series_prefix', description: 'Up to 8 letters or digits, unique in the company', type: 'string'),
    new OA\Property(property: 'series_start_number', type: 'integer', nullable: true),
    new OA\Property(property: 'series_yearly_reset', type: 'boolean', nullable: true),
    new OA\Property(property: 'series_padding', type: 'integer', nullable: true),
    new OA\Property(property: 'currency', type: 'string'),
    new OA\Property(property: 'document_language', type: 'string', enum: ['it', 'de', 'fr', 'en'], nullable: true),
    new OA\Property(property: 'supplier_fiscal_regime', description: 'RegimeFiscale of the supplier, RF01 by default', type: 'string', nullable: true),
    new OA\Property(property: 'default_vat_rate', description: 'Required for SAL', type: 'string', nullable: true),
    new OA\Property(property: 'default_vat_nature', type: 'string', nullable: true),
    new OA\Property(property: 'vat_legal_reference', type: 'string', nullable: true),
    new OA\Property(property: 'payment_terms_days', type: 'integer', nullable: true),
    new OA\Property(property: 'payment_terms_code', type: 'string', nullable: true),
    new OA\Property(property: 'notes', type: 'string', nullable: true),
])]
#[OA\Schema(schema: 'SbReasonRequest', required: ['reason'], type: 'object', properties: [
    new OA\Property(property: 'reason', type: 'string'),
])]
#[OA\Schema(schema: 'SbAcceptanceRequest', required: ['signed_on', 'reference'], type: 'object', properties: [
    new OA\Property(property: 'signed_on', type: 'string', format: 'date'),
    new OA\Property(property: 'reference', type: 'string'),
    new OA\Property(property: 'document', description: 'PDF, JPG or PNG', type: 'string', format: 'binary', nullable: true),
])]
#[OA\Schema(schema: 'SbRunRequest', required: ['agreement_id', 'period_from', 'period_to'], type: 'object', properties: [
    new OA\Property(property: 'agreement_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'period_from', type: 'string', format: 'date'),
    new OA\Property(property: 'period_to', type: 'string', format: 'date'),
    new OA\Property(property: 'source_ids', description: 'Bill only these sources', type: 'array', items: new OA\Items(type: 'string', format: 'uuid'), nullable: true),
    new OA\Property(property: 'generate', description: 'Number the run and store its files at once (creation only)', type: 'boolean', nullable: true),
])]
#[OA\Schema(schema: 'SbSdiOutcomeRequest', required: ['outcome'], type: 'object', properties: [
    new OA\Property(property: 'outcome', type: 'string', enum: ['DELIVERED', 'ACCEPTED', 'REJECTED']),
    new OA\Property(property: 'message', description: 'Required for REJECTED', type: 'string', nullable: true),
])]
#[OA\Schema(schema: 'SbPortalAcceptRequest', required: ['accepted'], type: 'object', properties: [
    new OA\Property(property: 'accepted', type: 'boolean', example: true),
])]
final class SelfBillingOpenApi {}
