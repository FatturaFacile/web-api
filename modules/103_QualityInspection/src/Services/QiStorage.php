<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

/**
 * Where the files of the module live: the private disk of the application, under tenants/{tenant}/quality-inspection.
 */
final class QiStorage
{
    public static function disk(): string
    {
        return (string) config('filesystems.private_disk', config('filesystems.default', 'local'));
    }

    public static function directory(?string $tenantId, string $area): string
    {
        return 'tenants/'.($tenantId ?? 'global').'/quality-inspection/'.$area;
    }
}
