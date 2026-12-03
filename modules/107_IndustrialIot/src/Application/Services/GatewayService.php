<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Arr;
use Modules\IndustrialIot\Domain\Enums\HeartbeatStatus;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Exceptions\IndustrialIotException;
use Modules\IndustrialIot\Domain\Services\NodeMappingValidator;
use Modules\IndustrialIot\Infrastructure\Drivers\ProtocolDriverRegistry;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;
use Modules\IndustrialIot\Models\MachineTelemetrySample;

/**
 * CRUD of the machine gateways, the static connection test and the validation of the node mapping.
 */
final class GatewayService
{
    private const array FIELDS = [
        'work_center_id', 'asset_id', 'name', 'code', 'protocol_type', 'endpoint_url_or_topic', 'node_mappings',
        'micro_stop_threshold_seconds', 'nominal_cycle_time_seconds', 'kwh_unit_cost_rate', 'is_active',
    ];

    public function __construct(private readonly TenantContext $tenantContext, private readonly ProtocolDriverRegistry $drivers) {}

    /**
     * @return LengthAwarePaginator<int, IoTGateway>
     */
    public function paginate(?string $search, ?string $protocol, int $perPage): LengthAwarePaginator
    {
        return IoTGateway::query()
            ->with('workCenter')
            ->when($search !== null && $search !== '', static function ($query) use ($search): void {
                $like = '%'.mb_strtolower((string) $search).'%';
                $query->where(static function ($inner) use ($like): void {
                    $inner->whereRaw('LOWER(name) LIKE ?', [$like])->orWhereRaw('LOWER(code) LIKE ?', [$like]);
                });
            })
            ->when($protocol !== null && $protocol !== '', static fn ($query) => $query->where('protocol_type', $protocol))
            ->orderBy('name')
            ->paginate($perPage);
    }

    public function find(string $id): IoTGateway
    {
        return IoTGateway::query()->with('workCenter')->find($id) ?? throw IndustrialIotException::because('gateway_not_found', [], 404);
    }

    /**
     * Gateway named by an edge collector: by id or by code.
     */
    public function resolve(?string $id, ?string $code): IoTGateway
    {
        $gateway = match (true) {
            $id !== null && $id !== '' => IoTGateway::query()->find($id),
            $code !== null && $code !== '' => IoTGateway::query()->where('code', $code)->first(),
            default => null,
        };

        return $gateway ?? throw IndustrialIotException::because('gateway_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): IoTGateway
    {
        $attributes = Arr::only($data, self::FIELDS);
        $attributes['tenant_id'] = (string) $this->tenantContext->getTenantId();
        $attributes['heartbeat_status'] = HeartbeatStatus::OFFLINE->value;

        if (array_key_exists('auth_config', $data) && is_array($data['auth_config'])) {
            $attributes['auth_config_encrypted'] = $data['auth_config'];
        }

        return IoTGateway::query()->create($attributes)->refresh()->load('workCenter');
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): IoTGateway
    {
        $gateway = $this->find($id);
        $attributes = Arr::only($data, self::FIELDS);

        if (array_key_exists('auth_config', $data) && is_array($data['auth_config'])) {
            $attributes['auth_config_encrypted'] = $data['auth_config'];
        }

        $gateway->fill($attributes)->save();

        return $gateway->refresh()->load('workCenter');
    }

    public function delete(string $id): void
    {
        $this->find($id)->delete();
    }

    /**
     * Static diagnosis of the connection settings: the cloud API cannot reach plant networks, so reachability follows the last heartbeat of the edge
     * collector that serves the gateway.
     *
     * @return array{reachable: bool, latency_ms: int|null, protocol_type: string, issues: list<string>}
     */
    public function testConnection(string $id): array
    {
        $gateway = $this->find($id);
        $issues = $this->drivers->for($gateway->protocol_type)->configurationIssues($gateway);
        $silence = $gateway->last_heartbeat_at === null ? null : (int) $gateway->last_heartbeat_at->diffInSeconds(now(), true);
        $status = HeartbeatStatus::fromSilence($silence);

        if ($status !== HeartbeatStatus::ONLINE) {
            $issues[] = 'no_recent_heartbeat';
        }

        return [
            'reachable' => $status === HeartbeatStatus::ONLINE && ! in_array('endpoint_invalid', $issues, true),
            'latency_ms' => null,
            'protocol_type' => $gateway->protocol_type->value,
            'issues' => array_values(array_unique($issues)),
        ];
    }

    /**
     * @param  array<string, mixed>  $mappings
     * @return array{valid: bool, errors: array<string, list<string>>}
     */
    public function validateMappings(ProtocolType $protocol, array $mappings): array
    {
        $errors = NodeMappingValidator::validate($protocol, $mappings);

        return ['valid' => $errors === [], 'errors' => $errors];
    }

    /**
     * Recent downlink commands and uplink samples of a gateway (the bidirectional log).
     *
     * @return array{downlinks: list<MachineDownlinkDispatch>, uplinks: list<MachineTelemetrySample>}
     */
    public function logs(string $id): array
    {
        $gateway = $this->find($id);

        return [
            'downlinks' => MachineDownlinkDispatch::query()->where('gateway_id', $gateway->id)->orderByDesc('dispatched_at')->limit(10)->get()->all(),
            'uplinks' => MachineTelemetrySample::query()->where('gateway_id', $gateway->id)->orderByDesc('recorded_at')->limit(20)->get()->all(),
        ];
    }
}
