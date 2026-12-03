<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml;

use Modules\FiscalEngine\Contracts\XmlSchemaValidatorInterface;
use Modules\FiscalEngine\Exceptions\FiscalEngineException;

/**
 * Adapter registry of the schema validators, keyed by schema identifier. A module registers its own validator behind the interface.
 */
final class XmlSchemaValidatorRegistry
{
    /**
     * @var array<string, XmlSchemaValidatorInterface>
     */
    private array $validators = [];

    /**
     * @param  iterable<XmlSchemaValidatorInterface>  $validators
     */
    public function __construct(iterable $validators = [])
    {
        foreach ($validators as $validator) {
            $this->register($validator);
        }
    }

    public function register(XmlSchemaValidatorInterface $validator): void
    {
        $this->validators[$validator->schema()] = $validator;
    }

    public function has(string $schema): bool
    {
        return isset($this->validators[$schema]);
    }

    /**
     * @throws FiscalEngineException unknown_xml_schema
     */
    public function get(string $schema): XmlSchemaValidatorInterface
    {
        return $this->validators[$schema] ?? throw FiscalEngineException::because('unknown_xml_schema', ['schema' => $schema]);
    }

    /**
     * @return list<string>
     */
    public function schemas(): array
    {
        $schemas = array_keys($this->validators);
        sort($schemas);

        return $schemas;
    }
}
