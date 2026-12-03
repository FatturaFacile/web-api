<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Services;

use Closure;
use Modules\PlatformScalability\Support\DataSource;
use Modules\PlatformScalability\Support\Export\RowWriters;
use Modules\PlatformScalability\Support\ScalabilityException;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Memory flat exports: the rows are read in id keyed chunks (lazyById, constant cost on any depth) and written one by one to a stream, either the HTTP
 * response (synchronous stream, capped) or a temporary file that a queued export task then moves to the shared disk.
 */
final class StreamExporter
{
    public function __construct(private readonly DataQuery $queries) {}

    /**
     * Writes the rows of the source to the stream and returns how many were written.
     *
     * @param  resource  $stream
     * @param  array<string, mixed>  $params
     * @param  Closure(int): void|null  $onRow  called with the running row count
     */
    public function write($stream, DataSource $source, array $params, string $format, ?Closure $onRow = null, ?Closure $shouldStop = null): int
    {
        $writer = RowWriters::make($format);
        $writer->begin($stream, $source->columns);
        $count = 0;

        foreach ($this->queries->filtered($source, $params)->lazyById((int) config('scalability.streaming.chunk_size', 1000)) as $model) {
            $writer->row($stream, $this->queries->row($source, $model));
            $count++;

            if ($onRow !== null) {
                $onRow($count);
            }

            if ($shouldStop !== null && $count % 500 === 0 && $shouldStop()) {
                break;
            }
        }

        $writer->end($stream);

        return $count;
    }

    /**
     * Streams the dataset to the client as it is read. A set above the synchronous ceiling must use an export task.
     *
     * @param  array<string, mixed>  $params
     */
    public function response(DataSource $source, array $params, string $format): StreamedResponse
    {
        $writer = RowWriters::make($format);
        $max = (int) config('scalability.streaming.max_sync_rows', 200_000);

        if ($this->queries->filtered($source, $params)->orderBy('id')->offset($max)->limit(1)->exists()) {
            throw ScalabilityException::streamTooLarge($max);
        }

        $name = $source->key.'-'.now()->format('Ymd-His').'.'.$writer->extension();

        return new StreamedResponse(function () use ($source, $params, $format): void {
            $out = fopen('php://output', 'wb');

            if ($out === false) {
                return;
            }

            $this->write($out, $source, $params, $format, null, null);
            fclose($out);
        }, 200, [
            'Content-Type' => $writer->mime(),
            'Content-Disposition' => 'attachment; filename="'.$name.'"',
            'Cache-Control' => 'no-store',
            'X-Accel-Buffering' => 'no',
        ]);
    }
}
