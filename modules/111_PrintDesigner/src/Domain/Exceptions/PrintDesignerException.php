<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Lang;
use Modules\PrintDesigner\Domain\Support\Violation;
use RuntimeException;

/**
 * Domain error of the print designer. The code is stable, translated by the client (`PRINTD.ERR.<code>`) and by the API (lang
 * `print_designer.errors.<code>`). Rendered as an RFC 7807 problem; a non compliant layout carries the list of violations.
 */
final class PrintDesignerException extends RuntimeException
{
    /**
     * @param  array<string, mixed>  $context
     * @param  list<Violation>  $violations
     */
    public function __construct(
        private readonly string $errorCode,
        private readonly array $context = [],
        private readonly int $httpStatus = 422,
        private readonly array $violations = [],
    ) {
        parent::__construct($errorCode);
    }

    /**
     * @param  array<string, mixed>  $context
     */
    public static function because(string $code, array $context = [], int $status = 422): self
    {
        return new self($code, $context, $status);
    }

    /**
     * @param  list<Violation>  $violations
     */
    public static function notCompliant(array $violations): self
    {
        return new self('layout_not_compliant', [], 422, $violations);
    }

    public function errorCode(): string
    {
        return $this->errorCode;
    }

    /**
     * @return list<Violation>
     */
    public function violations(): array
    {
        return $this->violations;
    }

    public function render(Request $request): JsonResponse
    {
        $key = 'print_designer.errors.'.$this->errorCode;
        $body = [
            'type' => 'https://httpstatuses.com/'.$this->httpStatus,
            'title' => $this->errorCode,
            'status' => $this->httpStatus,
            'detail' => Lang::has($key) ? __($key, array_map('strval', array_filter($this->context, 'is_scalar'))) : $this->errorCode,
            'code' => $this->errorCode,
        ];

        if ($this->context !== []) {
            $body['context'] = $this->context;
        }

        if ($this->violations !== []) {
            $body['violations'] = array_map(fn (Violation $violation): array => $this->localised($violation), $this->violations);
        }

        return response()->json($body, $this->httpStatus, ['Content-Type' => 'application/problem+json']);
    }

    /**
     * @return array<string, mixed>
     */
    private function localised(Violation $violation): array
    {
        $key = 'print_designer.violations.'.$violation->code;
        $data = $violation->toArray();
        $data['message'] = Lang::has($key) ? __($key, array_map('strval', array_filter($violation->params, 'is_scalar'))) : $violation->code;

        return $data;
    }
}
