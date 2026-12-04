<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Ports;

use Modules\OpenApiInvoice\Application\Dto\GatewayResponse;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Enums\ReceiptKind;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiGatewayException;

/**
 * Every operation of the OpenAPI.com Invoice API (invoice.openapi.json, 66 operations). All methods throw
 * OpenApiGatewayException when the API answers with an error or cannot be reached.
 *
 * @throws OpenApiGatewayException
 */
interface OpenApiInvoiceGatewayInterface
{
    // --- Company configurations: GET|POST /{CC}-configurations, GET|PATCH|DELETE /{CC}-configurations/{fiscal_id} (IT, FR, DE, BE) ---

    public function listConfigurations(OpenApiCountry $country): GatewayResponse;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function createConfiguration(OpenApiCountry $country, array $payload): GatewayResponse;

    public function getConfiguration(OpenApiCountry $country, string $fiscalId): GatewayResponse;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function updateConfiguration(OpenApiCountry $country, string $fiscalId, array $payload): GatewayResponse;

    public function deleteConfiguration(OpenApiCountry $country, string $fiscalId): GatewayResponse;

    // --- IT stores: PATCH /IT-configurations/{fiscal_id}/stores/{store_id}[/cash_registers/{cr_id}] ---

    /**
     * @param  array<string, mixed>  $payload
     */
    public function updateStoreCashRegisters(string $fiscalId, string $storeId, array $payload): GatewayResponse;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function updateCashRegister(string $fiscalId, string $storeId, string $cashRegisterId, array $payload): GatewayResponse;

    // --- FR Annuaire: GET|PATCH|DELETE /FR-configurations/{fiscal_id}/annuaire ---

    public function getAnnuaire(string $fiscalId): GatewayResponse;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function updateAnnuaire(string $fiscalId, array $payload): GatewayResponse;

    public function deleteAnnuaire(string $fiscalId): GatewayResponse;

    // --- Invoices: GET|POST /{CC}-invoices, GET /{CC}-invoices/{id} (IT, FR, DE, BE), POST /WW-invoices ---

    /**
     * @param  array<string, mixed>  $filters  fiscal_id, document_number, state[], direction[], type, issue_date, skip, limit
     */
    public function listInvoices(OpenApiCountry $country, array $filters = []): GatewayResponse;

    public function getInvoice(OpenApiCountry $country, string $id): GatewayResponse;

    /**
     * GET /IT-invoices/{id} as the original XML or as a PDF courtesy copy.
     *
     * @param  'xml'|'pdf'  $format
     */
    public function getItalianInvoiceDocument(string $id, string $format): GatewayResponse;

    /**
     * POST /IT-invoices: the FatturaPA XML, optionally signed on the fly with the credentials of the signature service.
     */
    public function sendItalianInvoice(string $xml, ?string $signatureUser = null, ?string $signaturePassword = null): GatewayResponse;

    /**
     * POST /FR-invoices, /DE-invoices, /BE-invoices, /WW-invoices.
     *
     * @param  array<string, mixed>  $payload
     */
    public function sendInvoice(OpenApiCountry $country, array $payload): GatewayResponse;

    public function validateItalianInvoice(string $xml): GatewayResponse;

    /**
     * POST /IT-invoices_import: an external XML invoice (base64 / plain) recorded without a new transmission.
     *
     * @param  array<string, mixed>  $payload
     */
    public function importItalianInvoice(array $payload): GatewayResponse;

    /**
     * POST /IT-invoices_supplier_simulate: sandbox only, simulates an incoming supplier invoice.
     *
     * @param  array<string, mixed>  $payload
     */
    public function simulateSupplierInvoice(array $payload): GatewayResponse;

    /**
     * POST /FR-invoices/{id}/response: the buyer lifecycle status (accepted, disputed, rejected, payment sent...).
     *
     * @param  array<string, mixed>  $payload
     */
    public function respondToFrenchInvoice(string $id, array $payload): GatewayResponse;

    // --- FR e-reporting and payment notifications ---

    /**
     * @param  array<string, mixed>  $payload
     */
    public function createEReport(array $payload): GatewayResponse;

    /**
     * @param  array<string, mixed>  $filters  fiscal_id, state, type, kind, skip, limit
     */
    public function listEReports(array $filters = []): GatewayResponse;

    public function getEReport(string $id): GatewayResponse;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function createPaymentNotification(array $payload): GatewayResponse;

    // --- Receipts and e-receipts: /IT-receipts, /IT-e-receipts ---

    /**
     * @param  array<string, mixed>  $filters
     */
    public function listReceipts(ReceiptKind $kind, array $filters = []): GatewayResponse;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function createReceipt(ReceiptKind $kind, array $payload): GatewayResponse;

    public function getReceipt(ReceiptKind $kind, string $id): GatewayResponse;

    /**
     * PATCH: the partial or total return of the products of a sale.
     *
     * @param  array<string, mixed>  $payload
     */
    public function updateReceipt(ReceiptKind $kind, string $id, array $payload): GatewayResponse;

    /**
     * DELETE: the cancellation (void) of a receipt.
     */
    public function deleteReceipt(ReceiptKind $kind, string $id): GatewayResponse;

    public function getReturnableItems(string $id): GatewayResponse;

    // --- Cashiers: /IT-cashiers ---

    public function listCashiers(): GatewayResponse;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function createCashier(array $payload): GatewayResponse;

    public function getCashier(string $id): GatewayResponse;

    public function deleteCashier(string $id): GatewayResponse;

    // --- Stores: /IT-store/{id}, /IT-store/{id}/{action}, /IT-store-events ---

    /**
     * DELETE /IT-store/{id}: discards the store (and its PEM) with the reason of the decommissioning.
     *
     * @param  array<string, mixed>  $payload
     */
    public function discardStore(string $id, array $payload): GatewayResponse;

    /**
     * PATCH /IT-store/{id}: (re)activates the store for one or more years.
     *
     * @param  array<string, mixed>  $payload
     */
    public function activateStore(string $id, array $payload): GatewayResponse;

    /**
     * POST /IT-store/{id}/{action}: close | emergency-report | offline-communication | inactivity-communication.
     *
     * @param  array<string, mixed>  $payload
     */
    public function runStoreAction(string $id, string $action, array $payload = []): GatewayResponse;

    /**
     * @param  array<string, mixed>  $filters  store_id, fiscal_id, limit, skip
     */
    public function listStoreEvents(array $filters = []): GatewayResponse;

    public function getStoreEvent(string $id): GatewayResponse;
}
