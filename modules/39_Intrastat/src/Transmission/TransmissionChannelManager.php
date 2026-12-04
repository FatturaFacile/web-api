<?php

declare(strict_types=1);

namespace Modules\Intrastat\Transmission;

use Illuminate\Contracts\Container\Container;
use Modules\Intrastat\Transmission\Contracts\IntrastatTransmissionChannel;
use Modules\Intrastat\Transmission\Exceptions\IntrastatTransmissionException;

/**
 * Resolves the channel by code (`sandbox` or `adm`); `adm` follows `intrastat.transmission.adm.driver` (https or sftp).
 * Resolved from the container, so a deployment or a test can rebind any channel.
 */
final readonly class TransmissionChannelManager
{
    public const array Channels = ['sandbox', 'adm'];

    public function __construct(private Container $container) {}

    public function defaultChannel(): string
    {
        return (string) config('intrastat.transmission.default', 'sandbox');
    }

    /**
     * @throws IntrastatTransmissionException for an unknown channel or driver
     */
    public function channel(?string $code = null): IntrastatTransmissionChannel
    {
        $code ??= $this->defaultChannel();

        return $this->container->make(match ($code) {
            'sandbox' => SandboxTransmissionChannel::class,
            'adm' => match ((string) config('intrastat.transmission.adm.driver', 'https')) {
                'https' => AdmHttpsTransmissionChannel::class,
                'sftp' => AdmSftpTransmissionChannel::class,
                default => throw new IntrastatTransmissionException('Unknown ADM driver: use https or sftp.'),
            },
            default => throw new IntrastatTransmissionException("Unknown transmission channel [{$code}]."),
        });
    }
}
