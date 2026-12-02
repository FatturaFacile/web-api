<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Stored XML export of an OSS / IOSS return with its checksum and the XSD validation outcome.
 *
 * @property string $file_name
 * @property string $schema_version
 * @property string $sha256_checksum
 * @property bool $xsd_valid
 * @property list<string>|null $validation_errors
 * @property string $xml_payload
 */
final class OssXmlFile extends BaseEnterpriseModel
{
    protected $table = 'tax_engine_oss_xml_files';

    protected function casts(): array
    {
        return ['xsd_valid' => 'boolean', 'validation_errors' => 'array'];
    }
}
