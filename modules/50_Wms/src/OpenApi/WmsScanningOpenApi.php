<?php

declare(strict_types=1);

namespace Modules\Wms\OpenApi;

use OpenApi\Attributes as OA;

/**
 * Mobile and handheld scanning (Mod 055): GS1 / RFID decoding, guided warehouse flows with feedback directives, offline sync and
 * the scanner device registry.
 */
#[OA\Tag(name: 'WMS Scanning', description: 'Barcode, QR and RFID scanning for handheld terminals (Zebra, Honeywell, Datalogic, UHF RFID readers, phone cameras): GS1 decoding, guided receiving, putaway, picking, packing and counting, offline sync with idempotent events and conflicts, device registry and provisioning profiles')]
final class WmsScanningOpenApi {}
