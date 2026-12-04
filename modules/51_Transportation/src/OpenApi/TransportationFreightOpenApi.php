<?php

declare(strict_types=1);

namespace Modules\Transportation\OpenApi;

use OpenApi\Attributes as OA;

/**
 * Records and payloads of the typed tariff surcharges and of the rating zones of the Transportation management (TMS) endpoints (Mod 237).
 */
#[OA\Schema(schema: 'TransportationTariffSurcharge', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'carrier_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'tariff_table_id', type: 'string', format: 'uuid', nullable: true),
    new OA\Property(property: 'surcharge_type', type: 'string', enum: ['adr', 'tail_lift', 'island', 'toll', 'fuel', 'other']),
    new OA\Property(property: 'calc_mode', type: 'string', enum: ['percent', 'fixed']),
    new OA\Property(property: 'value', type: 'string', example: '12.5000'),
    new OA\Property(property: 'label', type: 'string', nullable: true),
    new OA\Property(property: 'is_active', type: 'boolean'),
    new OA\Property(property: 'created_at', type: 'string', format: 'date-time'),
    new OA\Property(property: 'updated_at', type: 'string', format: 'date-time'),
])]
#[OA\Schema(schema: 'TransportationTariffSurchargeRequest', type: 'object', required: ['carrier_id', 'surcharge_type', 'calc_mode', 'value'], properties: [
    new OA\Property(property: 'carrier_id', description: 'Create only', type: 'string', format: 'uuid'),
    new OA\Property(property: 'tariff_table_id', description: 'Limits the surcharge to one tariff table of the carrier', type: 'string', format: 'uuid', nullable: true),
    new OA\Property(property: 'surcharge_type', description: 'adr, tail_lift, island and toll apply when the shipment asks for them; fuel and other always apply', type: 'string', enum: ['adr', 'tail_lift', 'island', 'toll', 'fuel', 'other']),
    new OA\Property(property: 'calc_mode', description: 'percent of the base amount (at most 100) or fixed amount', type: 'string', enum: ['percent', 'fixed']),
    new OA\Property(property: 'value', type: 'string', example: '12.5'),
    new OA\Property(property: 'label', type: 'string', maxLength: 120, nullable: true),
    new OA\Property(property: 'is_active', type: 'boolean'),
])]
#[OA\Schema(schema: 'TransportationZone', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'country', type: 'string', example: 'CH'),
    new OA\Property(property: 'code', type: 'string', example: 'CH-1'),
    new OA\Property(property: 'name', type: 'string'),
    new OA\Property(property: 'is_active', type: 'boolean'),
    new OA\Property(property: 'is_global', description: 'A global reference zone is read only', type: 'boolean'),
    new OA\Property(property: 'prefixes', type: 'array', items: new OA\Items(properties: [new OA\Property(property: 'id', type: 'string', format: 'uuid'), new OA\Property(property: 'postcode_prefix', type: 'string')])),
])]
#[OA\Schema(schema: 'TransportationZoneRequest', type: 'object', required: ['country', 'code', 'name'], properties: [
    new OA\Property(property: 'country', type: 'string', minLength: 2, maxLength: 2),
    new OA\Property(property: 'code', description: 'Unique per country; the name the tariff bands use as origin or destination zone', type: 'string', maxLength: 30),
    new OA\Property(property: 'name', type: 'string', maxLength: 120),
    new OA\Property(property: 'is_active', type: 'boolean'),
])]
#[OA\Schema(schema: 'TransportationZonePrefix', type: 'object', properties: [
    new OA\Property(property: 'id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'zone_id', type: 'string', format: 'uuid'),
    new OA\Property(property: 'country', type: 'string'),
    new OA\Property(property: 'postcode_prefix', type: 'string'),
    new OA\Property(property: 'is_global', type: 'boolean'),
])]
#[OA\Schema(schema: 'TransportationZonePrefixRequest', type: 'object', required: ['postcode_prefix'], properties: [
    new OA\Property(property: 'zone_id', description: 'Create only', type: 'string', format: 'uuid'),
    new OA\Property(property: 'postcode_prefix', description: 'Every postcode of the country that starts with it belongs to the zone (the longest prefix wins)', type: 'string', maxLength: 12),
])]
final class TransportationFreightOpenApi {}
