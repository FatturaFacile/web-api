<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Kind of a configuration item of the customer CMDB.
 */
enum AssetType: string
{
    use HasValues;

    case SERVER = 'server';
    case FIREWALL = 'firewall';
    case NAS = 'nas';
    case ENDPOINT = 'endpoint';
    case NETWORK_DEVICE = 'network_device';
    case CLOUD_TENANT = 'cloud_tenant';
    case SOFTWARE_LICENSE = 'software_license';
    case OTHER = 'other';
}
