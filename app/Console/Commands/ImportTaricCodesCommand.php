<?php

declare(strict_types=1);

namespace App\Console\Commands;

use App\Services\Customs\TaricImportService;
use Illuminate\Console\Command;
use InvalidArgumentException;

/**
 * Bulk import of the HS/CN/TARIC catalog from a CSV or XML file.
 */
final class ImportTaricCodesCommand extends Command
{
    protected $signature = 'fatturafacile:customs:import-taric {file : Path of the CSV or XML file} {--format=auto : csv, xml or auto (file extension)} {--dry-run : Validate and count without writing}';

    protected $description = 'Import HS/CN/TARIC codes with validity dates, duties and measures from CSV or XML';

    public function handle(TaricImportService $importer): int
    {
        try {
            $result = $importer->import((string) $this->argument('file'), (string) $this->option('format'), (bool) $this->option('dry-run'));
        } catch (InvalidArgumentException $exception) {
            $this->error($exception->getMessage());

            return self::FAILURE;
        }

        $this->info(($this->option('dry-run') ? '[dry run] ' : '')."created {$result['created']}, updated {$result['updated']}, skipped {$result['skipped']}.");

        foreach ($result['errors'] as $error) {
            $this->warn($error);
        }

        return $result['errors'] === [] ? self::SUCCESS : self::FAILURE;
    }
}
