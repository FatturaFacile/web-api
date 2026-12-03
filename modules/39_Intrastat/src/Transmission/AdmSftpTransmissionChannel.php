<?php

declare(strict_types=1);

namespace Modules\Intrastat\Transmission;

use Illuminate\Support\Facades\Storage;
use Modules\Intrastat\Transmission\Contracts\IntrastatTransmissionChannel;
use Modules\Intrastat\Transmission\Exceptions\IntrastatTransmissionException;
use Throwable;

/**
 * Uploads the file to the SFTP drop directory configured in `intrastat.transmission.adm.sftp`. An upload gives no protocol:
 * the receipt of the receiving service is recorded afterwards with the submit action of the list.
 */
final class AdmSftpTransmissionChannel implements IntrastatTransmissionChannel
{
    public function name(): string
    {
        return 'adm_sftp';
    }

    public function transmit(string $fileName, string $content): TransmissionReceipt
    {
        /** @var array<string, mixed> $config */
        $config = (array) config('intrastat.transmission.adm.sftp');

        if (empty($config['host']) || empty($config['username']) || (empty($config['password']) && empty($config['private_key']))) {
            throw new IntrastatTransmissionException('The ADM SFTP drop is not configured (INTRASTAT_ADM_SFTP_*).');
        }

        try {
            $disk = Storage::build(array_filter([
                'driver' => 'sftp', 'host' => $config['host'], 'port' => (int) ($config['port'] ?? 22), 'username' => $config['username'],
                'password' => $config['password'] ?? null, 'privateKey' => $config['private_key'] ?? null, 'passphrase' => $config['passphrase'] ?? null,
                'root' => $config['root'] ?? '/', 'timeout' => (int) config('intrastat.transmission.adm.timeout', 30), 'throw' => true,
            ], static fn (mixed $value): bool => $value !== null));

            $disk->put($fileName, $content);
        } catch (Throwable $exception) {
            throw new IntrastatTransmissionException('The file could not be uploaded to the ADM SFTP drop.', 0, $exception);
        }

        return new TransmissionReceipt($this->name(), null, 'Uploaded to the ADM SFTP drop: record the protocol of the receipt with the submit action.');
    }
}
