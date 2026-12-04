<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Transport;

use RuntimeException;

/**
 * The device (or the cloud service) could not be reached or did not answer within the timeout of the device.
 */
final class DeviceUnreachableException extends RuntimeException {}
