import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from appspec import COMMANDS

ROOT = sys.argv[1]
HEADER = "// <copyright file=\"{0}\" company=\"Fattura Facile\">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n"

OPT = {"text": "string?", "exact": "string?", "choice": "string?", "number": "decimal?", "int": "int?", "guid": "Guid?", "date": "DateOnly?", "bool": "bool?", "json": "JsonElement?"}
READ = {"text": "ReadString", "exact": "ReadString", "choice": "ReadString", "number": "ReadDecimal", "int": "ReadInt", "guid": "ReadGuid", "date": "ReadDateOnly", "bool": "ReadBoolean", "json": "ReadStructure"}


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(text)


def words(snake):
    return snake.replace("_", " ")


for c in COMMANDS:
    name = c["name"]
    ns = c["ns"]
    has_id = "id" in c
    fields = c["fields"]
    # ---- command
    cmd = HEADER.format(name + "Command.cs")
    uses = ["FatturaFacile.Application.Messaging"] + c.get("usings", [])
    if any(k == "json" for (_, k, _, _, _) in fields):
        uses.insert(0, "System.Text.Json")
    cmd += "".join("using " + u + ";\n" for u in sorted(set(uses), key=lambda x: (not x.startswith("System"), x))) + "\nnamespace FatturaFacile.Application.Buying." + ns + ";\n\n"
    cmd += "/// <summary>\n/// " + c["doc"] + "\n/// </summary>\n"
    cmd += "public sealed record " + name + "Command : ICommand<" + c["result"] + ">, ITransactionalRequest\n{\n"
    if has_id:
        cmd += "    /// <summary>\n    /// Gets the identifier of the record the route addresses.\n    /// </summary>\n    public Guid Id { get; init; }\n\n"
    props = []
    for (prop, kind, snake, req, o) in fields:
        d = "\"" + snake + "\" field" + (" (required)" if req else "")
        props.append("    /// <summary>\n    /// Gets the " + d + ".\n    /// </summary>\n    public Optional<" + OPT[kind] + "> " + prop + " { get; init; }\n")
    cmd += "\n".join(props) + "}\n"
    write(os.path.join(ROOT, "FatturaFacile.Application", "Buying", ns, name + "Command.cs"), cmd)

    # ---- validator
    val = HEADER.format(name + "CommandValidator.cs")
    vuses = {"FatturaFacile.Application.Sales.BoundedContext", "FluentValidation"}
    for (prop, kind, snake, req, o) in fields:
        if kind == "choice":
            v = o["values"]
            if v.startswith("Incoterms"):
                vuses.add("FatturaFacile.Domain.Sales")
            else:
                vuses.add("FatturaFacile.Domain.Buying")
    val += "".join("using " + u + ";\n" for u in sorted(vuses, key=lambda x: (not x.startswith("System"), x))) + "\nnamespace FatturaFacile.Application.Buying." + ns + ";\n\n"
    val += "/// <summary>\n/// Validates <see cref=\"" + name + "Command\"/> with the rules of the Laravel form request.\n/// </summary>\n"
    val += "public sealed class " + name + "CommandValidator : AbstractValidator<" + name + "Command>\n{\n"
    val += "    /// <summary>\n    /// Initializes a new instance of the <see cref=\"" + name + "CommandValidator\"/> class.\n    /// </summary>\n"
    val += "    public " + name + "CommandValidator()\n    {\n"
    for (prop, kind, snake, req, o) in fields:
        sel = "c => c." + prop + ".Value"
        r = "Required" if req else "Optional"
        if o.get("prohibited"):
            val += "        _ = RuleFor(" + sel + ").Null().WithMessage(\"The " + words(snake) + " field is prohibited.\").OverridePropertyName(\"" + snake + "\");\n"
            continue
        if kind == "text":
            val += "        this." + r + "Text(" + sel + ", \"" + snake + "\", " + str(o["max"]) + ");\n"
        elif kind == "exact":
            val += "        this." + r + "ExactText(" + sel + ", \"" + snake + "\", " + str(o["size"]) + ");\n"
        elif kind == "choice":
            val += "        this." + r + "Choice(" + sel + ", \"" + snake + "\", " + o["values"] + ");\n"
        elif kind == "number":
            mn = o.get("min", "null")
            mx = o.get("max", "null")
            val += "        this." + r + "Number(" + sel + ", \"" + snake + "\", min: " + mn + ", max: " + mx + ");\n"
            if "gt" in o:
                val += "        _ = RuleFor(" + sel + ").GreaterThan(" + o["gt"] + ").WithMessage(\"The " + words(snake) + " field must be greater than 0.\").OverridePropertyName(\"" + snake + "\");\n"
        elif kind == "int":
            mn = str(o["min"]) if "min" in o else "null"
            mx = str(o["max"]) if "max" in o else "null"
            val += "        this." + r + "Integer(" + sel + ", \"" + snake + "\", min: " + mn + ", max: " + mx + ");\n"
        else:
            if kind == "guid" and not req:
                val += "        _ = RuleFor(" + sel + ").NotEqual(Guid.Empty).WithMessage(SbcRules.Selected(\"" + snake + "\")).OverridePropertyName(\"" + snake + "\");\n"
            if req:
                val += "        _ = RuleFor(" + sel + ").NotNull().WithMessage(SbcRules.Required(\"" + snake + "\")).OverridePropertyName(\"" + snake + "\");\n"
        if "after" in o:
            other, label = o["after"]
            val += "        _ = RuleFor(" + sel + ")\n            .Must((c, value) => value is null || c." + other + ".Value is null || value >= c." + other + ".Value)\n"
            val += "            .WithMessage(\"The " + words(snake) + " field must be a date after or equal to " + label + ".\")\n            .OverridePropertyName(\"" + snake + "\");\n"
    val += "    }\n}\n"
    write(os.path.join(ROOT, "FatturaFacile.Application", "Buying", ns, name + "CommandValidator.cs"), val)

    # ---- payload
    pay = HEADER.format(name + "Payload.cs")
    pay += "using System.Text.Json;\nusing FatturaFacile.Api.Operations;\nusing FatturaFacile.Application.Buying." + ns + ";\nusing FluentValidation;\n\nnamespace FatturaFacile.Api.Buying;\n\n"
    pay += "/// <summary>\n/// The body of the \"" + name + "\" request, read field by field so that every type error is reported at once.\n/// </summary>\n"
    pay += "public sealed class " + name + "Payload\n{\n    private readonly JsonFieldReader _reader;\n    private readonly " + name + "Command _command;\n\n"
    pay += "    private " + name + "Payload(JsonFieldReader reader, " + name + "Command command)\n    {\n        _reader = reader;\n        _command = command;\n    }\n\n"
    pay += "    /// <summary>\n    /// Reads the payload from a JSON body.\n    /// </summary>\n    /// <param name=\"body\">The JSON body.</param>\n"
    if has_id:
        pay += "    /// <param name=\"id\">The identifier of the route.</param>\n"
    pay += "    /// <returns>The payload; type errors are kept for <see cref=\"EnsureTypesAsync\"/>.</returns>\n"
    pay += "    public static " + name + "Payload Parse(JsonElement body" + (", Guid id" if has_id else "") + ")\n    {\n"
    pay += "        var reader = new JsonFieldReader();\n        var command = new " + name + "Command\n        {\n"
    if has_id:
        pay += "            Id = id,\n"
    for (prop, kind, snake, req, o) in fields:
        pay += "            " + prop + " = reader." + READ[kind] + "(body, \"" + snake + "\"),\n"
    pay += "        };\n        return new " + name + "Payload(reader, command);\n    }\n\n"
    pay += "    /// <summary>\n    /// Builds the command and fails with every field error at once, see <see cref=\"JsonFieldReader.EnsureTypesAsync{T}\"/>.\n    /// </summary>\n"
    pay += "    /// <param name=\"validator\">The command validator.</param>\n    /// <param name=\"cancellationToken\">The cancellation token.</param>\n    /// <returns>The command.</returns>\n"
    pay += "    public Task<" + name + "Command> EnsureTypesAsync(IValidator<" + name + "Command> validator, CancellationToken cancellationToken) =>\n        _reader.EnsureTypesAsync(_command, validator, cancellationToken);\n}\n"
    write(os.path.join(ROOT, "FatturaFacile.Api", "Buying", name + "Payload.cs"), pay)

print("generated", len(COMMANDS))
