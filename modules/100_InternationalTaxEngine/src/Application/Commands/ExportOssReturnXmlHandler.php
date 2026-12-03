<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use App\Services\Tenancy\TenantContext;
use Modules\InternationalTaxEngine\Application\Services\OssXmlBuilder;
use Modules\InternationalTaxEngine\Application\Services\ThresholdTracker;
use Modules\InternationalTaxEngine\Domain\Enums\ReturnStatus;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Models\OssReturn;
use Modules\InternationalTaxEngine\Models\OssXmlFile;

/**
 * Builds the XML of a compiled return, validates it against the schema and stores it (with its SHA-256 checksum) in the XML file table linked from the
 * return. An invalid document is never stored or offered for download.
 */
final readonly class ExportOssReturnXmlHandler
{
    public function __construct(private OssXmlBuilder $builder, private ThresholdTracker $thresholds, private TenantContext $tenantContext) {}

    public function handle(ExportOssReturnXmlCommand $command): OssXmlFile
    {
        $return = OssReturn::query()->with('lines')->find($command->returnId) ?? throw TaxEngineException::because('return_not_found', [], 404);

        if ($return->status === ReturnStatus::Draft || $return->lines->isEmpty()) {
            throw TaxEngineException::because('return_not_ready', ['quarter' => $return->quarter_period], 409);
        }

        $identification = $this->thresholds->settings()->vat_identification_number ?: $this->tenantContext->getTenant()?->vat_number;

        if ($identification === null || $identification === '') {
            throw TaxEngineException::because('identification_number_missing');
        }

        $xml = $this->builder->build($return, (string) $identification);
        $errors = $this->builder->validate($xml);

        if ($errors !== []) {
            throw TaxEngineException::because('oss_xml_invalid', ['count' => count($errors), 'first' => $errors[0]]);
        }

        $file = OssXmlFile::create([
            'file_name' => $this->builder->fileName($return),
            'schema_version' => OssXmlBuilder::SCHEMA_VERSION,
            'sha256_checksum' => hash('sha256', $xml),
            'xsd_valid' => true,
            'validation_errors' => [],
            'xml_payload' => $xml,
            'created_by' => $command->actorUserId,
        ]);

        if ($return->status !== ReturnStatus::Submitted) {
            $return->forceFill(['exported_xml_file_id' => (string) $file->id, 'status' => ReturnStatus::Exported->value])->save();
        }

        return $file;
    }
}
