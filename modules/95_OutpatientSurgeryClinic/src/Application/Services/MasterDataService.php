<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\Schema;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Http\Resources\ClinicStaffResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\FeeRuleResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\KitResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\OperatingRoomResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\PayerConventionResource;
use Modules\OutpatientSurgeryClinic\Http\Resources\StockLotResource;
use Modules\OutpatientSurgeryClinic\Models\ClinicPayerConvention;
use Modules\OutpatientSurgeryClinic\Models\ClinicStaffMember;
use Modules\OutpatientSurgeryClinic\Models\FeeSplitRule;
use Modules\OutpatientSurgeryClinic\Models\ImplantStockLot;
use Modules\OutpatientSurgeryClinic\Models\OperatingRoom;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * CRUD of the master data of the clinic (operating rooms and recovery beds, staff, instrument kits, fee split rules, payer conventions, implant stock
 * lots). The global reference rows (no company) are read only; a record used by a procedure is deactivated or kept, never removed.
 */
final class MasterDataService
{
    /** @var array<string, array{model: class-string<Model>, fields: list<string>, resource: class-string, order: string}> */
    private const array ENTITIES = [
        'rooms' => ['model' => OperatingRoom::class, 'fields' => ['code', 'name', 'room_type', 'capabilities', 'turnover_minutes', 'sanitization_minutes', 'is_active'], 'resource' => OperatingRoomResource::class, 'order' => 'code'],
        'staff' => ['model' => ClinicStaffMember::class, 'fields' => ['user_id', 'name', 'role', 'license_number', 'email', 'is_active'], 'resource' => ClinicStaffResource::class, 'order' => 'name'],
        'kits' => ['model' => SterileInstrumentKit::class, 'fields' => ['code', 'name', 'instrument_count'], 'resource' => KitResource::class, 'order' => 'code'],
        'fee-rules' => ['model' => FeeSplitRule::class, 'fields' => ['role', 'tariff_code', 'rule_type', 'rule_value', 'deduct_room_rental', 'deduct_materials', 'is_active'], 'resource' => FeeRuleResource::class, 'order' => 'role'],
        'payer-conventions' => ['model' => ClinicPayerConvention::class, 'fields' => ['code', 'name', 'payer_type', 'jurisdiction', 'coverage_percent', 'deductible_amount', 'copay_percent', 'ceiling_amount', 'is_active'], 'resource' => PayerConventionResource::class, 'order' => 'code'],
        'stock-lots' => ['model' => ImplantStockLot::class, 'fields' => ['gtin', 'lot_number', 'serial_number', 'expiry_date', 'device_name', 'manufacturer', 'supplier', 'is_consignment', 'quantity_on_hand', 'unit_cost'], 'resource' => StockLotResource::class, 'order' => 'device_name'],
    ];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @return class-string
     *
     * @throws ClinicException entity_unknown
     */
    public function resource(string $entity): string
    {
        return $this->definition($entity)['resource'];
    }

    /**
     * @param  array<string, mixed>  $filters  q, role, room_type, status, is_active
     * @return LengthAwarePaginator<int, Model>
     */
    public function paginate(string $entity, array $filters, int $perPage): LengthAwarePaginator
    {
        $definition = $this->definition($entity);
        $query = $definition['model']::query()->orderBy($definition['order']);

        foreach (['role', 'room_type', 'status', 'payer_type', 'jurisdiction'] as $field) {
            if (! empty($filters[$field]) && $this->hasColumn($definition['model'], $field)) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (isset($filters['is_active']) && $this->hasColumn($definition['model'], 'is_active')) {
            $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN));
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws ClinicException entity_unknown, master_not_found
     */
    public function find(string $entity, string $id): Model
    {
        $record = $this->definition($entity)['model']::query()->find($id);

        if ($record === null) {
            throw ClinicException::because('master_not_found', [], 404);
        }

        return $record;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(string $entity, array $data): Model
    {
        $definition = $this->definition($entity);
        $payload = Arr::only($data, $definition['fields']) + ['tenant_id' => (string) $this->tenantContext->getTenantId()];

        if ($entity === 'kits') {
            // A new kit goes through the sterilisation department before it can be booked.
            $payload['status'] = KitStatus::CONTAMINATED->value;
        }

        return $definition['model']::query()->create($payload)->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws ClinicException master_not_found, master_global_readonly
     */
    public function update(string $entity, string $id, array $data): Model
    {
        $record = $this->find($entity, $id);
        $this->assertOwn($record);
        $record->update(Arr::only($data, $this->definition($entity)['fields']));

        return $record->refresh();
    }

    /**
     * @throws ClinicException master_not_found, master_global_readonly, master_in_use
     */
    public function delete(string $entity, string $id): void
    {
        $record = $this->find($entity, $id);
        $this->assertOwn($record);

        $column = match ($entity) {
            'rooms' => ['operating_room_id', 'recovery_room_id'],
            'staff' => ['lead_surgeon_id', 'assistant_surgeon_id', 'anesthesiologist_id', 'scrub_nurse_id'],
            'kits' => ['sterile_instrument_kit_id'],
            default => [],
        };

        if ($column !== [] && SurgicalProcedure::query()->withTrashed()->where(static function ($query) use ($column, $id): void {
            foreach ($column as $field) {
                $query->orWhere($field, $id);
            }
        })->exists()) {
            throw ClinicException::because('master_in_use');
        }

        $record->delete();
    }

    /**
     * @return array{model: class-string<Model>, fields: list<string>, resource: class-string, order: string}
     */
    private function definition(string $entity): array
    {
        return self::ENTITIES[$entity] ?? throw ClinicException::because('entity_unknown', ['entity' => $entity], 404);
    }

    /**
     * @param  class-string<Model>  $model
     */
    private function hasColumn(string $model, string $column): bool
    {
        return Schema::hasColumn((new $model)->getTable(), $column);
    }

    private function assertOwn(Model $record): void
    {
        if ($record->getAttribute('tenant_id') === null) {
            throw ClinicException::because('master_global_readonly', [], 403);
        }
    }
}
