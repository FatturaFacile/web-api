<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Transport;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\RequestException;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Infrastructure\Protocols\EpsonFiscalXmlBuilder;
use Modules\FiscalPrinters\Infrastructure\Protocols\RchProtocolBuilder;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The real connections: HTTP for the Epson XML service and for the AdE cloud, a TCP socket for the Custom, RCH and ESC/POS printers.
 */
final class NetworkDeviceConnection
{
    public const string OperationReceipt = 'receipt';

    public const string OperationClosure = 'closure';

    public const string OperationStatus = 'status';

    public const string OperationTransmit = 'transmit';

    private const int MaxResponseBytes = 262144;

    /**
     * @throws DeviceUnreachableException
     */
    public function exchange(FiscalPrinterDevice $device, string $operation, string $payload): string
    {
        return match ($device->driver_protocol) {
            DriverProtocol::EpsonFiscalXml => $this->epson($device, $payload),
            DriverProtocol::AdeCloudDocumentoCommerciale => $this->cloud($device, $operation, $payload),
            DriverProtocol::SwissEscPos => $this->socket($device, (string) base64_decode($payload, true), false),
            DriverProtocol::CustomProtocol, DriverProtocol::RchProtocol => $this->socket($device, $payload, true),
        };
    }

    /**
     * A TCP connect, nothing sent: whether the device answers on its address.
     *
     * @throws DeviceUnreachableException
     */
    public function probe(FiscalPrinterDevice $device): void
    {
        if ($device->driver_protocol->isCloud()) {
            $this->cloudToken($device);

            return;
        }

        $connection = $this->open($device);
        fclose($connection);
    }

    private function epson(FiscalPrinterDevice $device, string $payload): string
    {
        $host = $this->host($device);
        $port = $device->port ?? 80;
        $scheme = $port === 443 ? 'https' : 'http';
        $url = sprintf('%s://%s:%d%s?devid=local_printer&timeout=%d', $scheme, $host, $port, EpsonFiscalXmlBuilder::Endpoint, $device->timeout_ms);

        try {
            return Http::timeout($this->seconds($device))->withBody($payload, 'text/xml; charset=utf-8')->post($url)->throw()->body();
        } catch (ConnectionException|RequestException $e) {
            throw new DeviceUnreachableException($e->getMessage(), 0, $e);
        }
    }

    private function cloud(FiscalPrinterDevice $device, string $operation, string $payload): string
    {
        $path = match ($operation) {
            self::OperationReceipt => '/documenti-commerciali',
            self::OperationClosure => '/chiusure',
            self::OperationTransmit => '/corrispettivi',
            default => '/stato',
        };

        try {
            return $this->cloudRequest($device)->withBody($payload, 'application/json')->post($this->cloudBase($device).$path)->throw()->body();
        } catch (ConnectionException|RequestException $e) {
            throw new DeviceUnreachableException($e->getMessage(), 0, $e);
        }
    }

    private function cloudRequest(FiscalPrinterDevice $device): PendingRequest
    {
        return Http::timeout($this->seconds($device))->withToken($this->cloudToken($device))->acceptJson();
    }

    private function cloudBase(FiscalPrinterDevice $device): string
    {
        $base = $device->driverSetting('ade_base_url');

        if ($base === null) {
            throw new DeviceUnreachableException('The AdE cloud service has no base URL configured.');
        }

        return rtrim($base, '/');
    }

    private function cloudToken(FiscalPrinterDevice $device): string
    {
        $id = $device->driverSetting('ade_client_id');
        $secret = $device->driverSetting('ade_client_secret');

        if ($id === null || $secret === null) {
            throw new DeviceUnreachableException('The AdE cloud credentials are not configured.');
        }

        return (string) Cache::remember('fiscal-printers:ade-token:'.$device->id, 3000, function () use ($device, $id, $secret): string {
            try {
                $response = Http::timeout($this->seconds($device))->asForm()->post($this->cloudBase($device).'/oauth/token', [
                    'grant_type' => 'client_credentials', 'client_id' => $id, 'client_secret' => $secret,
                ])->throw();
            } catch (ConnectionException|RequestException $e) {
                throw new DeviceUnreachableException($e->getMessage(), 0, $e);
            }

            return (string) $response->json('access_token');
        });
    }

    private function socket(FiscalPrinterDevice $device, string $payload, bool $expectAnswer): string
    {
        $connection = $this->open($device);
        stream_set_timeout($connection, 0, max(1, $device->timeout_ms) * 1000);

        try {
            if (fwrite($connection, $payload) === false) {
                throw new DeviceUnreachableException('The device did not accept the data.');
            }

            if (! $expectAnswer) {
                return '';
            }

            $buffer = '';

            while (strlen($buffer) < self::MaxResponseBytes && ! feof($connection)) {
                $chunk = fread($connection, 4096);

                if ($chunk === false || $chunk === '') {
                    break;
                }

                $buffer .= $chunk;

                if (str_contains($buffer, RchProtocolBuilder::Xoff) || preg_match('#</(response|CustomResponse|RchResponse)>#', $buffer) === 1) {
                    break;
                }
            }

            if ($buffer === '') {
                throw new DeviceUnreachableException('The device did not answer within the timeout.');
            }

            return $buffer;
        } finally {
            fclose($connection);
        }
    }

    /**
     * @return resource
     */
    private function open(FiscalPrinterDevice $device)
    {
        $address = sprintf('tcp://%s:%d', $this->host($device), $device->port ?? 9100);
        $connection = @stream_socket_client($address, $code, $message, $this->seconds($device));

        if ($connection === false) {
            throw new DeviceUnreachableException(sprintf('%s (%d)', $message !== '' ? $message : 'connection refused', $code));
        }

        return $connection;
    }

    private function host(FiscalPrinterDevice $device): string
    {
        $host = trim((string) $device->ip_address_or_serial_port);

        if ($host === '') {
            throw new DeviceUnreachableException('The device has no network address.');
        }

        return $host;
    }

    private function seconds(FiscalPrinterDevice $device): float
    {
        return max(1, $device->timeout_ms) / 1000;
    }
}
