<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\OpenApi;

use OpenApi\Attributes as OA;

/**
 * The token of the kiosk and hardware terminals: "<site id>.<secret>", issued per geofence site by the personnel office.
 */
#[OA\SecurityScheme(
    securityScheme: 'terminalToken',
    type: 'apiKey',
    in: 'header',
    name: 'X-Terminal-Token',
    description: 'Terminal token of a geofence site ("<site id>.<secret>"). Issue it with POST /api/v1/attendance/geofence-sites/{id}/kiosk-token.',
)]
final class AttendanceSecuritySchemes {}
