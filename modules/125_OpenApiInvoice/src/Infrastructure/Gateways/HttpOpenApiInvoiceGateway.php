<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Infrastructure\Gateways;

use InvalidArgumentException;
use Modules\OpenApiInvoice\Application\Dto\GatewayResponse;
use Modules\OpenApiInvoice\Application\Ports\OpenApiInvoiceGatewayInterface;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Enums\ReceiptKind;

/**
 * The OpenAPI.com Invoice API over HTTP: one method per operation of the specification.
 */
final class HttpOpenApiInvoiceGateway implements OpenApiInvoiceGatewayInterface
{
    public const array STORE_ACTIONS = ['close', 'emergency-report', 'offline-communication', 'inactivity-communication'];

    public function __construct(private readonly OpenApiHttpTransport $transport) {}

    public function listConfigurations(OpenApiCountry $country): GatewayResponse
    {
        return $this->transport->send('GET', $this->configurations($country));
    }

    public function createConfiguration(OpenApiCountry $country, array $payload): GatewayResponse
    {
        return $this->transport->send('POST', $this->configurations($country), json: $payload);
    }

    public function getConfiguration(OpenApiCountry $country, string $fiscalId): GatewayResponse
    {
        return $this->transport->send('GET', $this->configurations($country).'/'.rawurlencode($fiscalId));
    }

    public function updateConfiguration(OpenApiCountry $country, string $fiscalId, array $payload): GatewayResponse
    {
        return $this->transport->send('PATCH', $this->configurations($country).'/'.rawurlencode($fiscalId), json: $payload);
    }

    public function deleteConfiguration(OpenApiCountry $country, string $fiscalId): GatewayResponse
    {
        return $this->transport->send('DELETE', $this->configurations($country).'/'.rawurlencode($fiscalId));
    }

    public function updateStoreCashRegisters(string $fiscalId, string $storeId, array $payload): GatewayResponse
    {
        return $this->transport->send('PATCH', '/IT-configurations/'.rawurlencode($fiscalId).'/stores/'.rawurlencode($storeId), json: $payload);
    }

    public function updateCashRegister(string $fiscalId, string $storeId, string $cashRegisterId, array $payload): GatewayResponse
    {
        return $this->transport->send('PATCH', '/IT-configurations/'.rawurlencode($fiscalId).'/stores/'.rawurlencode($storeId).'/cash_registers/'.rawurlencode($cashRegisterId), json: $payload);
    }

    public function getAnnuaire(string $fiscalId): GatewayResponse
    {
        return $this->transport->send('GET', '/FR-configurations/'.rawurlencode($fiscalId).'/annuaire');
    }

    public function updateAnnuaire(string $fiscalId, array $payload): GatewayResponse
    {
        return $this->transport->send('PATCH', '/FR-configurations/'.rawurlencode($fiscalId).'/annuaire', json: $payload);
    }

    public function deleteAnnuaire(string $fiscalId): GatewayResponse
    {
        return $this->transport->send('DELETE', '/FR-configurations/'.rawurlencode($fiscalId).'/annuaire');
    }

    public function listInvoices(OpenApiCountry $country, array $filters = []): GatewayResponse
    {
        return $this->transport->send('GET', $this->invoices($country), $filters);
    }

    public function getInvoice(OpenApiCountry $country, string $id): GatewayResponse
    {
        return $this->transport->send('GET', $this->invoices($country).'/'.rawurlencode($id));
    }

    public function getItalianInvoiceDocument(string $id, string $format): GatewayResponse
    {
        $mime = match ($format) {
            'xml' => 'application/xml',
            'pdf' => 'application/pdf',
        };

        // The API selects the representation with the Content-Type header of the GET (see the description of GET /IT-invoices/{id}).
        return $this->transport->send('GET', '/IT-invoices/'.rawurlencode($id), headers: ['Content-Type' => $mime], accept: $mime);
    }

    public function sendItalianInvoice(string $xml, ?string $signatureUser = null, ?string $signaturePassword = null): GatewayResponse
    {
        $headers = array_filter(['X-Signature-User' => $signatureUser, 'X-Signature-Password' => $signaturePassword], static fn (?string $value): bool => $value !== null && $value !== '');

        return $this->transport->send('POST', '/IT-invoices', headers: $headers, raw: ['body' => $xml, 'type' => 'application/xml']);
    }

    public function sendInvoice(OpenApiCountry $country, array $payload): GatewayResponse
    {
        if ($country === OpenApiCountry::Italy) {
            throw new InvalidArgumentException('Italian invoices are transmitted as FatturaPA XML.');
        }

        return $this->transport->send('POST', $this->invoices($country), json: $payload);
    }

    public function validateItalianInvoice(string $xml): GatewayResponse
    {
        return $this->transport->send('POST', '/IT-invoices_validate', raw: ['body' => $xml, 'type' => 'application/xml']);
    }

    public function importItalianInvoice(array $payload): GatewayResponse
    {
        return $this->transport->send('POST', '/IT-invoices_import', json: $payload);
    }

    public function simulateSupplierInvoice(array $payload): GatewayResponse
    {
        return $this->transport->send('POST', '/IT-invoices_supplier_simulate', json: $payload);
    }

    public function respondToFrenchInvoice(string $id, array $payload): GatewayResponse
    {
        return $this->transport->send('POST', '/FR-invoices/'.rawurlencode($id).'/response', json: $payload);
    }

    public function createEReport(array $payload): GatewayResponse
    {
        return $this->transport->send('POST', '/FR-ereporting', json: $payload);
    }

    public function listEReports(array $filters = []): GatewayResponse
    {
        return $this->transport->send('GET', '/FR-ereporting', $filters);
    }

    public function getEReport(string $id): GatewayResponse
    {
        return $this->transport->send('GET', '/FR-ereporting/'.rawurlencode($id));
    }

    public function createPaymentNotification(array $payload): GatewayResponse
    {
        return $this->transport->send('POST', '/FR-payment-notifications', json: $payload);
    }

    public function listReceipts(ReceiptKind $kind, array $filters = []): GatewayResponse
    {
        return $this->transport->send('GET', $kind->path(), $filters);
    }

    public function createReceipt(ReceiptKind $kind, array $payload): GatewayResponse
    {
        return $this->transport->send('POST', $kind->path(), json: $payload);
    }

    public function getReceipt(ReceiptKind $kind, string $id): GatewayResponse
    {
        return $this->transport->send('GET', $kind->path().'/'.rawurlencode($id));
    }

    public function updateReceipt(ReceiptKind $kind, string $id, array $payload): GatewayResponse
    {
        return $this->transport->send('PATCH', $kind->path().'/'.rawurlencode($id), json: $payload);
    }

    public function deleteReceipt(ReceiptKind $kind, string $id): GatewayResponse
    {
        return $this->transport->send('DELETE', $kind->path().'/'.rawurlencode($id));
    }

    public function getReturnableItems(string $id): GatewayResponse
    {
        return $this->transport->send('GET', '/IT-e-receipts/'.rawurlencode($id).'/returnable-items');
    }

    public function listCashiers(): GatewayResponse
    {
        return $this->transport->send('GET', '/IT-cashiers');
    }

    public function createCashier(array $payload): GatewayResponse
    {
        return $this->transport->send('POST', '/IT-cashiers', json: $payload);
    }

    public function getCashier(string $id): GatewayResponse
    {
        return $this->transport->send('GET', '/IT-cashiers/'.rawurlencode($id));
    }

    public function deleteCashier(string $id): GatewayResponse
    {
        return $this->transport->send('DELETE', '/IT-cashiers/'.rawurlencode($id));
    }

    public function discardStore(string $id, array $payload): GatewayResponse
    {
        return $this->transport->send('DELETE', '/IT-store/'.rawurlencode($id), json: $payload);
    }

    public function activateStore(string $id, array $payload): GatewayResponse
    {
        return $this->transport->send('PATCH', '/IT-store/'.rawurlencode($id), json: $payload);
    }

    public function runStoreAction(string $id, string $action, array $payload = []): GatewayResponse
    {
        if (! in_array($action, self::STORE_ACTIONS, true)) {
            throw new InvalidArgumentException("Unsupported store action [{$action}].");
        }

        return $this->transport->send('POST', '/IT-store/'.rawurlencode($id).'/'.$action, json: $payload);
    }

    public function listStoreEvents(array $filters = []): GatewayResponse
    {
        return $this->transport->send('GET', '/IT-store-events', $filters);
    }

    public function getStoreEvent(string $id): GatewayResponse
    {
        return $this->transport->send('GET', '/IT-store-events/'.rawurlencode($id));
    }

    private function configurations(OpenApiCountry $country): string
    {
        if (! $country->hasConfigurations()) {
            throw new InvalidArgumentException("The {$country->value} domain has no company configurations.");
        }

        return $country->configurationsPath();
    }

    private function invoices(OpenApiCountry $country): string
    {
        return $country->invoicesPath();
    }
}
