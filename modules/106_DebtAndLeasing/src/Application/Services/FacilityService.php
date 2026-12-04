<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Models\BankGuaranteeSurety;
use Modules\DebtAndLeasing\Models\GuaranteeFacilityLine;
use Modules\DebtAndLeasing\Support\Defaults;

/**
 * Guarantee facilities (castelletto fideiussorio) with their utilization.
 */
final readonly class FacilityService
{
    public function __construct(private GuaranteeService $guarantees) {}

    /**
     * @return list<GuaranteeFacilityLine>
     */
    public function all(): array
    {
        return GuaranteeFacilityLine::query()->with('issuer:id,company_name,first_name,last_name')->orderBy('code')->get()->all();
    }

    public function find(string $id): GuaranteeFacilityLine
    {
        return GuaranteeFacilityLine::query()->with('issuer:id,company_name,first_name,last_name')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): GuaranteeFacilityLine
    {
        $data = Defaults::withoutNulls($data, ['is_active']);
        $facility = new GuaranteeFacilityLine;
        $facility->fill($data + ['created_by' => $userId]);
        $facility->save();

        return $this->find((string) $facility->id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): GuaranteeFacilityLine
    {
        $data = Defaults::withoutNulls($data, ['is_active']);
        $facility = GuaranteeFacilityLine::query()->findOrFail($id);
        if (isset($data['currency']) && $data['currency'] !== $facility->currency && BankGuaranteeSurety::query()->where('credit_facility_line_id', $facility->id)->exists()) {
            throw DebtLeasingException::because('facility_currency_locked');
        }
        $facility->fill($data);
        $facility->updated_by = $userId;
        $facility->save();

        return $this->find((string) $facility->id);
    }

    /**
     * @return array{used_amount: string, available_amount: string, utilization_percent: string}
     */
    public function utilization(GuaranteeFacilityLine $facility): array
    {
        $used = $this->guarantees->facilityUsage((string) $facility->id);
        $ceiling = (string) $facility->ceiling_amount;
        $available = bcsub($ceiling, $used, 2);
        $percent = bccomp($ceiling, '0', 4) > 0 ? bcmul(bcdiv($used, $ceiling, 6), '100', 2) : '0.00';

        return ['used_amount' => $used, 'available_amount' => $available, 'utilization_percent' => $percent];
    }
}
