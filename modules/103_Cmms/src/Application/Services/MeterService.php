<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\Cmms\Domain\Enums\MeterType;
use Modules\Cmms\Domain\Enums\ReadingSource;
use Modules\Cmms\Domain\Exceptions\CmmsRuleViolation;
use Modules\Cmms\Events\MeterReadingRecorded;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsMeterReading;
use Throwable;

/**
 * Usage counters of the assets. Readings come from the operators or, through the telemetry endpoint, from IoT gateways and MES systems; each one updates the
 * counter of the asset and wakes the usage based maintenance plans. A reading with an already known external reference is a retry and changes nothing.
 */
final class MeterService
{
    public function __construct(private readonly AssetService $assets) {}

    /**
     * @return LengthAwarePaginator<int, CmmsMeterReading>
     */
    public function paginate(string $assetId, int $perPage): LengthAwarePaginator
    {
        return CmmsMeterReading::query()->where('asset_id', $assetId)->orderByDesc('recorded_at')->paginate($perPage);
    }

    public function record(CmmsAsset $asset, float $value, ReadingSource $source, ?string $recordedAt, ?string $userId, ?string $externalRef = null, ?string $notes = null): CmmsMeterReading
    {
        $at = $recordedAt !== null && $recordedAt !== '' ? CarbonImmutable::parse($recordedAt) : CarbonImmutable::now();

        if ($at->isFuture() && $at->diffInMinutes(now(), true) > 5) {
            throw CmmsRuleViolation::because('READING_IN_FUTURE');
        }

        $result = DB::transaction(function () use ($asset, $value, $source, $at, $userId, $externalRef, $notes): array {
            $locked = CmmsAsset::query()->lockForUpdate()->findOrFail($asset->id);

            if ($externalRef !== null && $externalRef !== '') {
                $known = CmmsMeterReading::query()->where('asset_id', $locked->id)->where('external_ref', $externalRef)->first();

                if ($known !== null) {
                    return [$known, false];
                }
            }

            $previous = CmmsMeterReading::query()->where('asset_id', $locked->id)->where('recorded_at', '<=', $at)->orderByDesc('recorded_at')->orderByDesc('created_at')->first();
            $base = $previous !== null ? (float) $previous->reading_value : (float) $locked->current_reading;

            if ($previous !== null && $value < $base) {
                throw CmmsRuleViolation::because('READING_DECREASING', ['previous' => $base, 'reading' => $value]);
            }

            $reading = CmmsMeterReading::query()->create([
                'asset_id' => $locked->id,
                'reading_value' => $value,
                'delta' => round(max(0.0, $value - $base), 3),
                'source' => $source,
                'recorded_at' => $at,
                'recorded_by' => $userId,
                'external_ref' => $externalRef !== '' ? $externalRef : null,
                'notes' => $notes,
            ]);

            if ($locked->last_reading_at === null || $at->greaterThanOrEqualTo($locked->last_reading_at)) {
                $locked->forceFill([
                    'current_reading' => $value,
                    'last_reading_at' => $at,
                    'meter_type' => $locked->meter_type ?? MeterType::Custom,
                ])->save();
            }

            return [$reading, true];
        });

        [$reading, $created] = $result;

        if ($created) {
            try {
                MeterReadingRecorded::dispatch((string) $asset->id, $value);
            } catch (Throwable) {
                // The reading is stored; a failing plan evaluation is retried by the scheduled evaluation.
            }
        }

        return $reading->refresh();
    }

    /**
     * One message of the telemetry endpoint: the asset is found by id, code or barcode.
     *
     * @param  array<string, mixed>  $message
     */
    public function ingest(array $message, ?string $userId): CmmsMeterReading
    {
        $asset = $this->assets->resolve($message);

        return $this->record(
            $asset,
            (float) $message['reading_value'],
            ReadingSource::from((string) ($message['source'] ?? ReadingSource::Iot->value)),
            isset($message['recorded_at']) ? (string) $message['recorded_at'] : null,
            $userId,
            isset($message['external_ref']) ? (string) $message['external_ref'] : null,
            isset($message['notes']) ? (string) $message['notes'] : null,
        );
    }

    /**
     * @param  list<array<string, mixed>>  $messages
     * @return array{accepted: int, rejected: int, results: list<array<string, mixed>>}
     */
    public function ingestBatch(array $messages, ?string $userId, CmmsDictionary $dictionary, ?string $locale): array
    {
        $results = [];
        $accepted = 0;
        $rejected = 0;

        foreach ($messages as $index => $message) {
            try {
                $reading = $this->ingest($message, $userId);
                $accepted++;
                $results[] = ['index' => $index, 'status' => 'accepted', 'reading' => ['id' => $reading->id, 'asset_id' => $reading->asset_id, 'reading_value' => $reading->reading_value, 'delta' => $reading->delta]];
            } catch (CmmsRuleViolation $violation) {
                $rejected++;
                $results[] = ['index' => $index, 'status' => 'rejected', 'error' => $dictionary->text($locale, 'CMMS.ERR.'.$violation->errorCode(), array_filter($violation->context(), 'is_scalar')), 'code' => $violation->errorCode()];
            }
        }

        return ['accepted' => $accepted, 'rejected' => $rejected, 'results' => $results];
    }
}
